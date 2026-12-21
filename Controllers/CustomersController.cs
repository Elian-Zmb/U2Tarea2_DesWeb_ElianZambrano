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

namespace NorthwindWeb.Controllers
{
    [Authorize(Roles = "Administrador, Vendedor")]
    public class CustomersController : Controller
    {
        private readonly NorthwindContext _context;

        public CustomersController(NorthwindContext context)
        {
            _context = context;
        }

        // GET: Clientes
        public async Task<IActionResult> Index()
        {
            //return View(await _context.Customers.ToListAsync());
            
            var clientes = await _context.Customers

            //.Where(c => c.Country == "Germany" && EF.Functions.ILike(c.CompanyName, "a%"));
            //return View(await clientes.ToListAsync());

            //4. Mostrar las primeras 8 compañías cuyos nombres comiencen con A o B. Ordenar primero por país de la Z a la A y después por nombre de compañía de la A a la Z.
            /*
            .Where(c => c.CompanyName.StartsWith("A") || c.CompanyName.StartsWith("B"))
            .OrderByDescending(c => c.Country)
            .ThenBy(c => c.CompanyName)
            .Take(8);
            */


            //11. Mostrar los clientes de France o UK cuyo cargo de contacto contenga la palabra Manager. Ordenar primero por cargo de la A a la Z y después por compañía de la Z a la A.
            /*
            .Where(c => (c.Country == "France" || c.Country == "UK")
                && c.ContactTitle != null
                && c.ContactTitle.Contains("Manager"))
            .OrderBy(c => c.ContactTitle)
            .ThenByDescending(c => c.CompanyName)
            .ToListAsync();
            */

            //3. Obtener los clientes de London. Ordenar primero por cargo de contacto de la Z a la A y después por nombre de compañía de la A a la Z.
            /*
            .Where(c => (c.Country == "France" || c.Country == "UK")
                && c.ContactTitle != null
                && c.ContactTitle.Contains("Manager"))
            .OrderBy(c => c.ContactTitle)
            .ThenByDescending(c => c.CompanyName)
            */

            //14. Una aplicación muestra 5 clientes por página. Obtener la segunda página de los clientes de Brazil, ordenando primero por ciudad de la A a la Z y después por compañía de la Z a la A.
            /*
            .Where(c => c.Country == "Brazil")
            .OrderBy(c => c.City)
            .ThenByDescending(c => c.CompanyName)
            .Skip(5)
            .Take(5);
            */

            //20.Mostrar los primeros 5 clientes de UK, ordenados primero por ciudad de la A a la Z y después por compañía de la Z a la A. Incorporar mediante ViewBag un indicador que determine si existe al menos un cliente de UK cuyo cargo de contacto contenga la palabra Sales.

             .Where(c => c.Country == "UK")
             .OrderBy(c => c.City)
             .ThenByDescending(c => c.CompanyName)
             .Take(5)
             .ToListAsync();

         ViewBag.TieneContactoSalesUK = await _context.Customers
             .AnyAsync(c => c.Country == "UK"
                         && c.ContactTitle != null
                         && c.ContactTitle.Contains("Sales"));

       

        return View(clientes);
        }

        // GET: Clientes/Detalles/5
        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customer = await _context.Customers
                .FirstOrDefaultAsync(m => m.CustomerId == id);
            if (customer == null)
            {
                return NotFound();
            }

            return View(customer);
        }

        // GET: Clientes/Crear
        public IActionResult Create()
        {
            return View();
        }

        // POST: Clientes/Crear
        // Para protegerse de ataques de sobrepublicación, habilitar solo las propiedades específicas que se desean enlazar.
        // Para más información, consultar http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CustomerId,CompanyName,ContactName,ContactTitle,Address,City,Region,PostalCode,Country,Phone,Fax")] Customer customer)
        {
            if (ModelState.IsValid)
            {
                _context.Add(customer);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(customer);
        }

        // GET: Clientes/Editar/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
            {
                return NotFound();
            }
            return View(customer);
        }

        // POST: Clientes/Editar/5
        // Para protegerse de ataques de sobrepublicación, habilitar solo las propiedades específicas que se desean enlazar.
        // Para más información, consultar http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("CustomerId,CompanyName,ContactName,ContactTitle,Address,City,Region,PostalCode,Country,Phone,Fax")] Customer customer)
        {
            if (id != customer.CustomerId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(customer);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CustomerExists(customer.CustomerId))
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
            return View(customer);
        }

        // GET: Clientes/Eliminar/5
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customer = await _context.Customers
                .FirstOrDefaultAsync(m => m.CustomerId == id);
            if (customer == null)
            {
                return NotFound();
            }

            return View(customer);
        }

        // POST: Clientes/Eliminar/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer != null)
            {
                _context.Customers.Remove(customer);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CustomerExists(string id)
        {
            return _context.Customers.Any(e => e.CustomerId == id);
        }
    }
}
