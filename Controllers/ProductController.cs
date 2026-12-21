using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NorthwindWeb.Data;
using NorthwindWeb.Models;
using Microsoft.AspNetCore.Authorization;

namespace NorthwindWeb.Controllers
{
    public class ProductController : Controller
    {
        private readonly NorthwindContext _context;

        public ProductController(NorthwindContext context)
        {
            _context = context;
        }

        // GET: Product
        public async Task<IActionResult> Index()
        {
            ViewBag.TotalProducts = await _context.Products.CountAsync();
            ViewBag.InStockProducts = await _context.Products.CountAsync(p => p.UnitsInStock > 0);

            decimal? promedio = await _context.Products.AverageAsync(p => p.UnitPrice);

            ViewBag.PromedioBag = promedio?.ToString("N2") ?? "Sin Datos";

            int pagina = 2;
            int tamanoPagina = 5;

            

            // var products = _context.Products
            //     .Include(p => p.Category)
            //     .Include(p => p.Supplier)
            //     .Where(p => p.UnitsInStock > 0)
            //     .OrderByDescending(p => p.UnitPrice)
            //     .ThenBy(p => p.ProductName)
            //     .Take(10);

            // var result = await _context.Products
            //     .Join(_context.Categories,
            //         p => p.CategoryId,
            //         c => c.CategoryId,
            //         (p, c) => new
            //         {
            //             p.ProductName,
            //             c.CategoryName
            //         })
            //     .OrderByDescending(pc => pc.ProductName)
            //     .Take(5)
            //     .ToListAsync();

            // ViewBag.ResultadoJoin = result
            //     .Select(x => $"{x.ProductName} — {x.CategoryName}")
            //     .ToList();

            // var products = _context.Products
            //     .Include(p => p.Category)
            //     .Include(p => p.Supplier)
            //     .Where(p => p.Category != null
            //         && p.Category.CategoryName == "Beverages"
            //         && p.Supplier != null
            //         && p.Supplier.CompanyName.StartsWith("A"))
            //     .OrderByDescending(p => p.UnitPrice)
            //     .ThenBy(p => p.ProductName);

            //Reporte de los 5 pedidos más recientes, mostrando el OrderId, CompanyName y OrderDate

            //35. Seleccionar productos de precio superior a 20. Ordenar por nombre del proveedor y después por nombre del producto, ambos ascendentes; omitir dos y mostrar los siguientes tres.
            
                // .Include(p => p.Category)
                // .Include(p => p.Supplier)
                // .Where(p => p.Category != null && p.Category.CategoryName == "Beverages")
                // .OrderByDescending(p => p.UnitPrice)
                // .ThenBy(p => p.ProductName)
                // .Skip((pagina - 1) * tamanoPagina)
                // .Take(tamanoPagina)
                // .ToListAsync();

            //14. Buscar productos cuya descripción de categoría contenga fish o sweet, sin distinguir mayúsculas y minúsculas, y cuyo precio sea igual o inferior a 30. Ordenar por categoría ascendente, precio ascendente e identificador ascendente. Omitir los tres primeros y recuperar los tres siguientes.
            
            var productos = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Where(p => p.UnitsInStock > 0 && p.UnitPrice > 30)
                .OrderByDescending(p => p.UnitPrice)
                .ThenBy(p => p.ProductName)
                .Take(6)
                .ToListAsync();

            return View(productos);
        }

        // GET: Product/Details/5
        public async Task<IActionResult> Details(short? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .FirstOrDefaultAsync(m => m.ProductId == id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // GET: Product/Create
        [Authorize(Roles = "Administrador, Vendedor")]
        public IActionResult Create()
        {
            ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "CategoryId");
            ViewData["SupplierId"] = new SelectList(_context.Suppliers, "SupplierId", "SupplierId");
            return View();
        }

        // POST: Product/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [Authorize(Roles = "Administrador, Vendedor")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ProductId,ProductName,SupplierId,CategoryId,QuantityPerUnit,UnitPrice,UnitsInStock,UnitsOnOrder,ReorderLevel,Discontinued")] Product product)
        {
            if (ModelState.IsValid)
            {
                _context.Add(product);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "CategoryId", product.CategoryId);
            ViewData["SupplierId"] = new SelectList(_context.Suppliers, "SupplierId", "SupplierId", product.SupplierId);
            return View(product);
        }

        // GET: Product/Edit/5
        [Authorize(Roles = "Administrador, Vendedor")]
        public async Task<IActionResult> Edit(short? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "CategoryId", product.CategoryId);
            ViewData["SupplierId"] = new SelectList(_context.Suppliers, "SupplierId", "SupplierId", product.SupplierId);
            return View(product);
        }

        // POST: Product/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador, Vendedor")]
        public async Task<IActionResult> Edit(short id, [Bind("ProductId,ProductName,SupplierId,CategoryId,QuantityPerUnit,UnitPrice,UnitsInStock,UnitsOnOrder,ReorderLevel,Discontinued")] Product product)
        {
            if (id != product.ProductId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(product);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductExists(product.ProductId))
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
            ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "CategoryId", product.CategoryId);
            ViewData["SupplierId"] = new SelectList(_context.Suppliers, "SupplierId", "SupplierId", product.SupplierId);
            return View(product);
        }

        // GET: Product/Delete/5
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(short? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .FirstOrDefaultAsync(m => m.ProductId == id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // POST: Product/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> DeleteConfirmed(short id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ProductExists(short id)
        {
            return _context.Products.Any(e => e.ProductId == id);
        }
    }
}
