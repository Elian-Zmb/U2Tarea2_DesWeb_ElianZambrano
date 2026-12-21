using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NorthwindWeb.Data;
using NorthwindWeb.Models;
using NorthwindWeb.Services;

namespace NorthwindWeb.Controllers
{
    [Authorize(Roles = "Administrador, Vendedor")]
    public class OrdersController : Controller
    {
        private readonly NorthwindContext _context;
        private readonly IOrderNotificationService _orderNotificationService;

        public OrdersController(
            NorthwindContext context,
            IOrderNotificationService orderNotificationService)
        {
            _context = context;
            _orderNotificationService = orderNotificationService;
        }

        // GET: Pedidos
        public async Task<IActionResult> Index()
        {
            var northwindContext = _context.Orders.Include(o => o.Customer).Include(o => o.Employee).Include(o => o.ShipViaNavigation);
            return View(await northwindContext.ToListAsync());
        }

        // GET: Pedidos/Detalles/5
        public async Task<IActionResult> Details(short? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.Employee)
                .Include(o => o.ShipViaNavigation)
                .FirstOrDefaultAsync(m => m.OrderId == id);
            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // GET: Pedidos/Crear
        public IActionResult Create()
        {
            CargarListasDesplegables();
            return View();
        }

        // POST: Pedidos/Crear
        // Para protegerse de ataques de sobrepublicación, habilitar solo las propiedades específicas que se desean enlazar.
        // Para más información, consultar http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("OrderId,CustomerId,EmployeeId,OrderDate,RequiredDate,ShippedDate,ShipVia,Freight,ShipName,ShipAddress,ShipCity,ShipRegion,ShipPostalCode,ShipCountry")] Order order)
        {
            if (ModelState.IsValid)
            {
                _context.Add(order);
                await _context.SaveChangesAsync();

                // Solo después de confirmar la persistencia en PostgreSQL se consultan
                // los nombres descriptivos y se envía la notificación HTML.
                var orderCompleto = await _context.Orders
                    .AsNoTracking()
                    .Include(o => o.Customer)
                    .Include(o => o.Employee)
                    .Include(o => o.ShipViaNavigation)
                    .FirstAsync(o => o.OrderId == order.OrderId);

                var resultado = await _orderNotificationService.NotifyNewOrderAsync(
                    orderCompleto,
                    User.Identity?.Name ?? "Usuario autenticado");

                if (resultado.Enviado)
                {
                    TempData["Exito"] = $"Pedido #{order.OrderId} registrado correctamente en PostgreSQL. Se envió la notificación HTML a {resultado.Destinatario}.";
                }
                else
                {
                    TempData["Advertencia"] = $"El pedido #{order.OrderId} se guardó correctamente en PostgreSQL, pero la notificación por correo no pudo enviarse ({resultado.MensajeError}).";
                }

                return RedirectToAction(nameof(Details), new { id = order.OrderId });
            }
            CargarListasDesplegables(order);
            return View(order);
        }

        private void CargarListasDesplegables(Order? order = null)
        {
            ViewData["CustomerId"] = new SelectList(
                _context.Customers,
                "CustomerId",
                "CompanyName",
                order?.CustomerId);
            ViewData["EmployeeId"] = new SelectList(
                _context.Employees
                    .OrderBy(e => e.LastName)
                    .ThenBy(e => e.FirstName)
                    .Select(e => new { e.EmployeeId, FullName = e.FirstName + " " + e.LastName }),
                "EmployeeId",
                "FullName",
                order?.EmployeeId);
            ViewData["ShipVia"] = new SelectList(
                _context.Shippers,
                "ShipperId",
                "CompanyName",
                order?.ShipVia);
        }

        // GET: Pedidos/Editar/5
        public async Task<IActionResult> Edit(short? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound();
            }
            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "CompanyName", order.CustomerId);
            ViewData["EmployeeId"] = new SelectList(
                _context.Employees.Select(e => new { e.EmployeeId, FullName = e.FirstName + " " + e.LastName }),
                "EmployeeId",
                "FullName",
                order.EmployeeId);
            ViewData["ShipVia"] = new SelectList(_context.Shippers, "ShipperId", "CompanyName", order.ShipVia);
            return View(order);
        }

        // POST: Pedidos/Editar/5
        // Para protegerse de ataques de sobrepublicación, habilitar solo las propiedades específicas que se desean enlazar.
        // Para más información, consultar http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(short id, [Bind("OrderId,CustomerId,EmployeeId,OrderDate,RequiredDate,ShippedDate,ShipVia,Freight,ShipName,ShipAddress,ShipCity,ShipRegion,ShipPostalCode,ShipCountry")] Order order)
        {
            if (id != order.OrderId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(order);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OrderExists(order.OrderId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "CompanyName", order.CustomerId);
            ViewData["EmployeeId"] = new SelectList(
                _context.Employees.Select(e => new { e.EmployeeId, FullName = e.FirstName + " " + e.LastName }),
                "EmployeeId",
                "FullName",
                order.EmployeeId);
            ViewData["ShipVia"] = new SelectList(_context.Shippers, "ShipperId", "CompanyName", order.ShipVia);
            return View(order);
        }

        // GET: Pedidos/Eliminar/5
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(short? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.Employee)
                .Include(o => o.ShipViaNavigation)
                .FirstOrDefaultAsync(m => m.OrderId == id);
            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // POST: Pedidos/Eliminar/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> DeleteConfirmed(short id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order != null)
            {
                _context.Orders.Remove(order);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool OrderExists(short id)
        {
            return _context.Orders.Any(e => e.OrderId == id);
        }
    }
}
