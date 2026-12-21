using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NorthwindWeb.Data;
using NorthwindWeb.Models;
using NorthwindWeb.ViewModels;

namespace NorthwindWeb.Controllers
{
    public class ProductsController : Controller
    {
        private readonly NorthwindContext _context;

        public ProductsController(NorthwindContext context)
        {
            _context = context;
        }

        // GET: /Products?ej=1 ... /Products?ej=55
        public async Task<IActionResult> Index(int? ej)
        {
            if (ej == null || ej < 1 || ej > 55)
            {
                var listado = await _context.Products
                    .Include(p => p.Category)
                    .Include(p => p.Supplier)
                    .OrderBy(p => p.ProductName)
                    .ToListAsync();

                ViewBag.Ejercicio = null;
                ViewBag.Titulo = "Listado general de productos";
                ViewBag.Conteo = listado.Count;
                ViewBag.ConteoReporte = 0;
                ViewBag.Indicadores = new List<IndicadorItem>();
                ViewBag.Columnas = new List<string>();
                ViewBag.Filas = new List<List<string>>();
                ViewBag.Nota = null;

                return View(listado);
            }

            var numero = ej.Value;
            var productos = new List<Product>();
            var indicadores = new List<IndicadorItem>();
            var columnas = new List<string>();
            var filas = new List<List<string>>();
            string? nota = null;
            var titulo = string.Empty;

            void SetReporte(IEnumerable<string> cols, IEnumerable<IEnumerable<string>> rows)
            {
                columnas = cols.ToList();
                filas = rows.Select(r => r.ToList()).ToList();
            }

            void Indicador(string etiqueta, string valor)
            {
                indicadores.Add(new IndicadorItem { Etiqueta = etiqueta, Valor = valor });
            }

            static string F(decimal? valor) =>
                valor.HasValue ? valor.Value.ToString("0.00", CultureInfo.InvariantCulture) : string.Empty;

            static string D(DateOnly? fecha) =>
                fecha.HasValue ? fecha.Value.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) : string.Empty;

            switch (numero)
            {
                case 1:
                    titulo = "Productos de mayor precio con stock";
                    productos = await _context.Products
                        .Include(p => p.Category)
                        .Include(p => p.Supplier)
                        .Where(p => p.UnitsInStock > 0 && p.UnitPrice > 30)
                        .OrderByDescending(p => p.UnitPrice)
                        .ThenBy(p => p.ProductName)
                        .Take(6)
                        .ToListAsync();
                    break;

                case 2:
                    titulo = "Productos «choco» en categorías «sweet»";
                    productos = await _context.Products
                        .Include(p => p.Category)
                        .Include(p => p.Supplier)
                        .Where(p => EF.Functions.ILike(p.ProductName, "%choco%")
                            && p.Category != null
                            && p.Category.Description != null
                            && EF.Functions.ILike(p.Category.Description, "%sweet%"))
                        .OrderBy(p => p.Category!.CategoryName)
                        .ThenByDescending(p => p.UnitPrice)
                        .ToListAsync();
                    break;

                case 3:
                    titulo = "Tres productos más caros de proveedores de Japan";
                    productos = await _context.Products
                        .Include(p => p.Category)
                        .Include(p => p.Supplier)
                        .Where(p => p.Supplier != null
                            && p.Supplier.Country == "Japan"
                            && p.UnitPrice >= 20)
                        .OrderByDescending(p => p.UnitPrice)
                        .ThenBy(p => p.ProductName)
                        .Take(3)
                        .ToListAsync();
                    break;

                case 4:
                    titulo = "Productos con stock de categorías terminadas en «ales»";
                    productos = await _context.Products
                        .Include(p => p.Category)
                        .Include(p => p.Supplier)
                        .Where(p => p.UnitsInStock > 0
                            && p.Category != null
                            && p.Category.Description != null
                            && EF.Functions.ILike(p.Category.Description, "%ales"))
                        .OrderByDescending(p => p.UnitsInStock)
                        .ThenBy(p => p.ProductName)
                        .Take(4)
                        .ToListAsync();
                    break;

                case 5:
                    titulo = "Productos de proveedores «Ltd.» con precio mayor a 10";
                    productos = await _context.Products
                        .Include(p => p.Category)
                        .Include(p => p.Supplier)
                        .Where(p => p.Supplier != null
                            && p.Supplier.CompanyName.EndsWith("Ltd.")
                            && p.UnitPrice > 10)
                        .OrderBy(p => p.Supplier!.CompanyName)
                        .ThenByDescending(p => p.UnitPrice)
                        .ThenBy(p => p.ProductName)
                        .Take(5)
                        .ToListAsync();
                    break;

                case 6:
                    titulo = "Productos de Paris cuyo nombre termina en «e»";
                    productos = await _context.Products
                        .Include(p => p.Category)
                        .Include(p => p.Supplier)
                        .Where(p => p.Supplier != null
                            && p.Supplier.City == "Paris"
                            && EF.Functions.ILike(p.ProductName, "%e"))
                        .OrderBy(p => p.ProductName)
                        .Take(3)
                        .ToListAsync();
                    break;

                case 7:
                    titulo = "Productos de France con categoría «chees»";
                    productos = await _context.Products
                        .Include(p => p.Category)
                        .Include(p => p.Supplier)
                        .Where(p => p.Supplier != null
                            && p.Supplier.Country == "France"
                            && p.Category != null
                            && p.Category.Description != null
                            && EF.Functions.ILike(p.Category.Description, "%chees%"))
                        .OrderBy(p => p.Supplier!.CompanyName)
                        .ThenByDescending(p => p.UnitPrice)
                        .ToListAsync();
                    break;

                case 8:
                    titulo = "Seafood de proveedores de Sweden o Germany";
                    productos = await _context.Products
                        .Include(p => p.Category)
                        .Include(p => p.Supplier)
                        .Where(p => p.Category != null
                            && p.Category.CategoryName == "Seafood"
                            && p.Supplier != null
                            && (p.Supplier.Country == "Sweden" || p.Supplier.Country == "Germany"))
                        .OrderBy(p => p.Supplier!.Country)
                        .ThenByDescending(p => p.UnitPrice)
                        .ThenBy(p => p.ProductName)
                        .ToListAsync();
                    break;

                case 9:
                    titulo = "Productos con stock de proveedores con «rue» en la dirección";
                    productos = await _context.Products
                        .Include(p => p.Category)
                        .Include(p => p.Supplier)
                        .Where(p => p.UnitsInStock > 0
                            && p.Supplier != null
                            && p.Supplier.Address != null
                            && EF.Functions.ILike(p.Supplier.Address, "%rue%"))
                        .OrderByDescending(p => p.Supplier!.City)
                        .ThenBy(p => p.Supplier!.CompanyName)
                        .ThenByDescending(p => p.UnitPrice)
                        .ToListAsync();
                    break;

                case 10:
                    titulo = "Productos «bottle» con precio mayor a 10";
                    productos = await _context.Products
                        .Include(p => p.Category)
                        .Include(p => p.Supplier)
                        .Where(p => p.QuantityPerUnit != null
                            && EF.Functions.ILike(p.QuantityPerUnit, "%bottle%")
                            && p.UnitPrice > 10)
                        .OrderBy(p => p.Category != null ? p.Category.CategoryName : string.Empty)
                        .ThenByDescending(p => p.Supplier != null ? p.Supplier.CompanyName : string.Empty)
                        .ThenByDescending(p => p.UnitPrice)
                        .Take(5)
                        .ToListAsync();
                    break;

                case 11:
                    titulo = "Productos de contactos «sales» con precio mayor a 10";
                    productos = await _context.Products
                        .Include(p => p.Category)
                        .Include(p => p.Supplier)
                        .Where(p => p.Supplier != null
                            && p.Supplier.ContactTitle != null
                            && EF.Functions.ILike(p.Supplier.ContactTitle, "%sales%")
                            && p.UnitPrice > 10)
                        .OrderBy(p => p.Supplier!.ContactTitle)
                        .ThenByDescending(p => p.Supplier!.Country)
                        .ThenBy(p => p.ProductName)
                        .ToListAsync();
                    break;

                case 12:
                    titulo = "Productos de proveedores de Italy con precio mayor o igual a 10";
                    productos = await _context.Products
                        .Include(p => p.Category)
                        .Include(p => p.Supplier)
                        .Where(p => p.Supplier != null
                            && p.Supplier.Country == "Italy"
                            && p.UnitPrice >= 10)
                        .OrderBy(p => p.Supplier!.City)
                        .ThenByDescending(p => p.Supplier!.CompanyName)
                        .ThenByDescending(p => p.UnitPrice)
                        .Take(6)
                        .ToListAsync();
                    break;

                case 13:
                    titulo = "Productos con stock de categorías «meats»";
                    productos = await _context.Products
                        .Include(p => p.Category)
                        .Include(p => p.Supplier)
                        .Where(p => p.UnitsInStock > 0
                            && p.Category != null
                            && p.Category.Description != null
                            && EF.Functions.ILike(p.Category.Description, "%meats%"))
                        .OrderByDescending(p => p.UnitsInStock)
                        .ThenBy(p => p.ProductName)
                        .ToListAsync();
                    break;

                case 14:
                    titulo = "Productos de categorías con «/» y precio mayor a 20";
                    productos = await _context.Products
                        .Include(p => p.Category)
                        .Include(p => p.Supplier)
                        .Where(p => p.Category != null
                            && p.Category.CategoryName.Contains("/")
                            && p.UnitPrice > 20)
                        .OrderByDescending(p => p.Category!.CategoryName)
                        .ThenByDescending(p => p.UnitPrice)
                        .ThenBy(p => p.ProductName)
                        .ToListAsync();
                    if (productos.Count == 0)
                    {
                        nota = "Ninguna categoría de Northwind contiene el carácter «/» en su nombre; por eso la consulta devuelve 0 filas.";
                    }
                    break;

                case 15:
                    titulo = "Productos con teléfono de proveedor con «(» y precio mayor a 40";
                    productos = await _context.Products
                        .Include(p => p.Category)
                        .Include(p => p.Supplier)
                        .Where(p => p.Supplier != null
                            && p.Supplier.Phone != null
                            && p.Supplier.Phone.Contains("(")
                            && p.UnitPrice > 40)
                        .OrderBy(p => p.Supplier!.Country)
                        .ThenByDescending(p => p.UnitPrice)
                        .Take(6)
                        .ToListAsync();
                    break;

                case 16:
                    titulo = "Productos de Brazil con categoría terminada en «ales»";
                    productos = await _context.Products
                        .Include(p => p.Category)
                        .Include(p => p.Supplier)
                        .Where(p => p.Supplier != null
                            && p.Supplier.Country == "Brazil"
                            && p.Category != null
                            && p.Category.Description != null
                            && EF.Functions.ILike(p.Category.Description, "%ales"))
                        .OrderBy(p => p.ProductName)
                        .Take(3)
                        .ToListAsync();
                    nota = "Pueden aparecer menos de tres productos porque deben cumplirse simultáneamente dos condiciones: proveedor de Brazil y categoría cuya descripción termine en «ales».";
                    break;

                case 17:
                    titulo = "Productos de proveedores «Trading» con precio mayor a 10";
                    productos = await _context.Products
                        .Include(p => p.Category)
                        .Include(p => p.Supplier)
                        .Where(p => p.Supplier != null
                            && EF.Functions.ILike(p.Supplier.CompanyName, "%Trading%")
                            && p.UnitPrice > 10)
                        .OrderByDescending(p => p.Supplier!.CompanyName)
                        .ThenBy(p => p.Category != null ? p.Category.CategoryName : string.Empty)
                        .ThenByDescending(p => p.UnitPrice)
                        .ToListAsync();
                    break;

                case 18:
                    titulo = "Productos de Canada con stock";
                    productos = await _context.Products
                        .Include(p => p.Category)
                        .Include(p => p.Supplier)
                        .Where(p => p.Supplier != null
                            && p.Supplier.Country == "Canada"
                            && p.UnitsInStock > 0)
                        .OrderBy(p => p.Supplier!.Region)
                        .ThenByDescending(p => p.Supplier!.City)
                        .ThenBy(p => p.ProductName)
                        .ToListAsync();
                    break;

                case 19:
                    titulo = "Productos de categorías «desserts» con precio mayor a 20";
                    productos = await _context.Products
                        .Include(p => p.Category)
                        .Include(p => p.Supplier)
                        .Where(p => p.Category != null
                            && p.Category.Description != null
                            && EF.Functions.ILike(p.Category.Description, "%desserts%")
                            && p.UnitPrice > 20)
                        .OrderByDescending(p => p.UnitPrice)
                        .ThenBy(p => p.ProductName)
                        .Take(4)
                        .ToListAsync();
                    break;

                case 20:
                    titulo = "Productos de France con proveedor terminado en «e»";
                    productos = await _context.Products
                        .Include(p => p.Category)
                        .Include(p => p.Supplier)
                        .Where(p => p.Supplier != null
                            && p.Supplier.Country == "France"
                            && EF.Functions.ILike(p.Supplier.CompanyName, "%e")
                            && p.UnitPrice > 15)
                        .OrderBy(p => p.Supplier!.CompanyName)
                        .ThenByDescending(p => p.Supplier!.City)
                        .ThenByDescending(p => p.UnitPrice)
                        .ToListAsync();
                    break;

                case 21:
                    titulo = "Segunda página de Beverages (5 por página)";
                    productos = await _context.Products
                        .Include(p => p.Category)
                        .Include(p => p.Supplier)
                        .Where(p => p.Category != null && p.Category.CategoryName == "Beverages")
                        .OrderByDescending(p => p.UnitPrice)
                        .ThenBy(p => p.ProductName)
                        .Skip(5)
                        .Take(5)
                        .ToListAsync();
                    break;

                case 22:
                    titulo = "Segunda página de Seafood (4 por página)";
                    productos = await _context.Products
                        .Include(p => p.Category)
                        .Include(p => p.Supplier)
                        .Where(p => p.Category != null && p.Category.CategoryName == "Seafood")
                        .OrderBy(p => p.Supplier != null ? p.Supplier.CompanyName : string.Empty)
                        .ThenByDescending(p => p.UnitPrice)
                        .ThenBy(p => p.ProductId)
                        .Skip(4)
                        .Take(4)
                        .ToListAsync();
                    break;

                case 23:
                    titulo = "Productos de France: omitir 2 y tomar 2";
                    productos = await _context.Products
                        .Include(p => p.Category)
                        .Include(p => p.Supplier)
                        .Where(p => p.Supplier != null && p.Supplier.Country == "France")
                        .OrderByDescending(p => p.Supplier!.City)
                        .ThenBy(p => p.Supplier!.CompanyName)
                        .ThenBy(p => p.ProductName)
                        .Skip(2)
                        .Take(2)
                        .ToListAsync();
                    break;

                case 24:
                    titulo = "Segunda página de productos de Germany (3 por página)";
                    productos = await _context.Products
                        .Include(p => p.Category)
                        .Include(p => p.Supplier)
                        .Where(p => p.Supplier != null && p.Supplier.Country == "Germany")
                        .OrderBy(p => p.Category != null ? p.Category.CategoryName : string.Empty)
                        .ThenByDescending(p => p.UnitsInStock)
                        .ThenBy(p => p.ProductId)
                        .Skip(3)
                        .Take(3)
                        .ToListAsync();
                    break;

                case 25:
                    titulo = "Tercera página de productos con «a» (5 por página)";
                    productos = await _context.Products
                        .Include(p => p.Category)
                        .Include(p => p.Supplier)
                        .Where(p => EF.Functions.ILike(p.ProductName, "%a%"))
                        .OrderBy(p => p.ProductName)
                        .ThenBy(p => p.ProductId)
                        .Skip(10)
                        .Take(5)
                        .ToListAsync();
                    break;

                case 26:
                    titulo = "Cuarta página de productos con precio mayor a 10 y stock";
                    productos = await _context.Products
                        .Include(p => p.Category)
                        .Include(p => p.Supplier)
                        .Where(p => p.UnitPrice > 10 && p.UnitsInStock > 0)
                        .OrderBy(p => p.Category != null ? p.Category.CategoryName : string.Empty)
                        .ThenByDescending(p => p.UnitPrice)
                        .ThenBy(p => p.ProductName)
                        .Skip(15)
                        .Take(5)
                        .ToListAsync();
                    break;

                case 27:
                    titulo = "Segunda página de Confections y registros omitidos";
                    var totalConfections = await _context.Products.CountAsync(p =>
                        p.Category != null && p.Category.CategoryName == "Confections");
                    productos = await _context.Products
                        .Include(p => p.Category)
                        .Include(p => p.Supplier)
                        .Where(p => p.Category != null && p.Category.CategoryName == "Confections")
                        .OrderByDescending(p => p.UnitPrice)
                        .ThenBy(p => p.ProductName)
                        .Skip(5)
                        .Take(5)
                        .ToListAsync();
                    Indicador("Registros omitidos con Skip", "5");
                    Indicador("Total de productos Confections", totalConfections.ToString());
                    Indicador("Registros mostrados", productos.Count.ToString());
                    break;

                case 28:
                    titulo = "Segunda página de productos con precio ≥ 20 y stock";
                    productos = await _context.Products
                        .Include(p => p.Category)
                        .Include(p => p.Supplier)
                        .Where(p => p.UnitPrice >= 20 && p.UnitsInStock > 0)
                        .OrderByDescending(p => p.UnitsInStock)
                        .ThenBy(p => p.UnitPrice)
                        .ThenBy(p => p.ProductId)
                        .Skip(4)
                        .Take(4)
                        .ToListAsync();
                    break;

                case 29:
                    titulo = "Productos de UK: omitir 2 y tomar 2";
                    productos = await _context.Products
                        .Include(p => p.Category)
                        .Include(p => p.Supplier)
                        .Where(p => p.Supplier != null && p.Supplier.Country == "UK")
                        .OrderBy(p => p.Supplier!.CompanyName)
                        .ThenByDescending(p => p.ProductName)
                        .Skip(2)
                        .Take(2)
                        .ToListAsync();
                    break;

                case 30:
                    titulo = "Tercera página de productos de USA (3 por página)";
                    productos = await _context.Products
                        .Include(p => p.Category)
                        .Include(p => p.Supplier)
                        .Where(p => p.Supplier != null && p.Supplier.Country == "USA")
                        .OrderBy(p => p.Supplier!.City)
                        .ThenByDescending(p => p.ProductName)
                        .ThenBy(p => p.ProductId)
                        .Skip(6)
                        .Take(3)
                        .ToListAsync();
                    break;

                case 31:
                    titulo = "Cinco productos más caros con stock e indicadores";
                    var totalGeneral = await _context.Products.CountAsync();
                    var totalConStock = await _context.Products.CountAsync(p => p.UnitsInStock > 0);
                    var totalMayor30 = await _context.Products.CountAsync(p => p.UnitPrice > 30);
                    Indicador("Total general de productos", totalGeneral.ToString());
                    Indicador("Productos con stock", totalConStock.ToString());
                    Indicador("Productos con precio > 30", totalMayor30.ToString());
                    productos = await _context.Products
                        .Include(p => p.Category)
                        .Include(p => p.Supplier)
                        .Where(p => p.UnitsInStock > 0)
                        .OrderByDescending(p => p.UnitPrice)
                        .ThenBy(p => p.ProductName)
                        .Take(5)
                        .ToListAsync();
                    break;

                case 32:
                    titulo = "Beverages más caros y reporte de categorías";
                    productos = await _context.Products
                        .Include(p => p.Category)
                        .Include(p => p.Supplier)
                        .Where(p => p.Category != null && p.Category.CategoryName == "Beverages")
                        .OrderByDescending(p => p.UnitPrice)
                        .ThenBy(p => p.ProductName)
                        .Take(5)
                        .ToListAsync();
                    var rep32 = await _context.Products
                        .Where(p => p.CategoryId != null)
                        .Join(_context.Categories, p => p.CategoryId, c => c.CategoryId,
                            (p, c) => new { c.CategoryName })
                        .GroupBy(x => x.CategoryName)
                        .Select(g => new { Categoria = g.Key, Cantidad = g.Count() })
                        .OrderByDescending(x => x.Cantidad)
                        .ThenBy(x => x.Categoria)
                        .ToListAsync();
                    SetReporte(new[] { "Categoría", "Cantidad de productos" },
                        rep32.Select(x => new[] { x.Categoria, x.Cantidad.ToString() }));
                    break;

                case 33:
                    titulo = "Productos de France y proveedores con más productos";
                    productos = await _context.Products
                        .Include(p => p.Category)
                        .Include(p => p.Supplier)
                        .Where(p => p.Supplier != null && p.Supplier.Country == "France")
                        .OrderBy(p => p.ProductName)
                        .Take(5)
                        .ToListAsync();
                    var rep33 = await _context.Products
                        .Where(p => p.SupplierId != null)
                        .Join(_context.Suppliers, p => p.SupplierId, s => s.SupplierId,
                            (p, s) => new { s.CompanyName })
                        .GroupBy(x => x.CompanyName)
                        .Select(g => new { Proveedor = g.Key, Cantidad = g.Count() })
                        .OrderByDescending(x => x.Cantidad)
                        .ThenBy(x => x.Proveedor)
                        .Take(5)
                        .ToListAsync();
                    SetReporte(new[] { "Proveedor", "Cantidad de productos" },
                        rep33.Select(x => new[] { x.Proveedor, x.Cantidad.ToString() }));
                    break;

                case 34:
                    titulo = "Cinco productos con mayor stock y reporte por categoría";
                    productos = await _context.Products
                        .Include(p => p.Category)
                        .Include(p => p.Supplier)
                        .OrderByDescending(p => p.UnitsInStock)
                        .ThenBy(p => p.ProductName)
                        .Take(5)
                        .ToListAsync();
                    var rep34 = await _context.Products
                        .Where(p => p.CategoryId != null)
                        .Join(_context.Categories, p => p.CategoryId, c => c.CategoryId,
                            (p, c) => new { c.CategoryName, p.UnitsInStock })
                        .GroupBy(x => x.CategoryName)
                        .Select(g => new
                        {
                            Categoria = g.Key,
                            Unidades = g.Sum(x => (int)(x.UnitsInStock ?? 0)),
                            Productos = g.Count()
                        })
                        .OrderByDescending(x => x.Unidades)
                        .ThenBy(x => x.Categoria)
                        .ToListAsync();
                    SetReporte(new[] { "Categoría", "Unidades en stock", "Cantidad de productos" },
                        rep34.Select(x => new[]
                        {
                            x.Categoria,
                            x.Unidades.ToString(),
                            x.Productos.ToString()
                        }));
                    break;

                case 35:
                    titulo = "Cinco productos con precio > 20 y reporte por país";
                    productos = await _context.Products
                        .Include(p => p.Category)
                        .Include(p => p.Supplier)
                        .Where(p => p.UnitPrice > 20)
                        .OrderByDescending(p => p.UnitPrice)
                        .ThenBy(p => p.ProductName)
                        .Take(5)
                        .ToListAsync();
                    var rep35 = await _context.Products
                        .Where(p => p.SupplierId != null)
                        .Join(_context.Suppliers, p => p.SupplierId, s => s.SupplierId,
                            (p, s) => new { s.Country, p.UnitPrice })
                        .Where(x => x.Country != null)
                        .GroupBy(x => x.Country)
                        .Select(g => new
                        {
                            Pais = g.Key,
                            Cantidad = g.Count(),
                            Promedio = g.Average(x => x.UnitPrice)
                        })
                        .OrderByDescending(x => x.Cantidad)
                        .ThenBy(x => x.Pais)
                        .Take(5)
                        .ToListAsync();
                    SetReporte(new[] { "País del proveedor", "Cantidad de productos", "Precio promedio" },
                        rep35.Select(x => new[]
                        {
                            x.Pais ?? string.Empty,
                            x.Cantidad.ToString(),
                            F(x.Promedio)
                        }));
                    break;

                case 36:
                    titulo = "Join Products-Categories: siete productos más caros";
                    var rep36 = await _context.Products
                        .Join(_context.Categories, p => p.CategoryId, c => c.CategoryId,
                            (p, c) => new { p.ProductName, c.CategoryName, p.UnitPrice })
                        .OrderByDescending(x => x.UnitPrice)
                        .ThenBy(x => x.ProductName)
                        .Take(7)
                        .ToListAsync();
                    SetReporte(new[] { "Producto", "Categoría", "Precio" },
                        rep36.Select(x => new[] { x.ProductName, x.CategoryName, F(x.UnitPrice) }));
                    break;

                case 37:
                    titulo = "Join Products-Suppliers: cinco productos de UK";
                    var rep37 = await _context.Products
                        .Join(_context.Suppliers, p => p.SupplierId, s => s.SupplierId,
                            (p, s) => new { p.ProductName, s.CompanyName, s.City, p.UnitPrice, s.Country })
                        .Where(x => x.Country == "UK")
                        .OrderBy(x => x.City)
                        .ThenByDescending(x => x.UnitPrice)
                        .Take(5)
                        .ToListAsync();
                    SetReporte(new[] { "Producto", "Proveedor", "Ciudad", "Precio" },
                        rep37.Select(x => new[]
                        {
                            x.ProductName,
                            x.CompanyName,
                            x.City ?? string.Empty,
                            F(x.UnitPrice)
                        }));
                    break;

                case 38:
                    titulo = "Join Categories-Products: cantidad por categoría";
                    var rep38 = await _context.Categories
                        .Join(_context.Products, c => c.CategoryId, p => p.CategoryId,
                            (c, p) => new { c.CategoryName })
                        .GroupBy(x => x.CategoryName)
                        .Select(g => new { Categoria = g.Key, Cantidad = g.Count() })
                        .OrderByDescending(x => x.Cantidad)
                        .ThenBy(x => x.Categoria)
                        .ToListAsync();
                    SetReporte(new[] { "Categoría", "Cantidad de productos" },
                        rep38.Select(x => new[] { x.Categoria, x.Cantidad.ToString() }));
                    break;

                case 39:
                    titulo = "Join Suppliers-Products: países con más productos";
                    var rep39 = await _context.Suppliers
                        .Join(_context.Products, s => s.SupplierId, p => p.SupplierId,
                            (s, p) => new { s.Country })
                        .Where(x => x.Country != null)
                        .GroupBy(x => x.Country)
                        .Select(g => new { Pais = g.Key, Cantidad = g.Count() })
                        .OrderByDescending(x => x.Cantidad)
                        .ThenBy(x => x.Pais)
                        .Take(5)
                        .ToListAsync();
                    SetReporte(new[] { "País", "Cantidad de productos" },
                        rep39.Select(x => new[] { x.Pais ?? string.Empty, x.Cantidad.ToString() }));
                    break;

                case 40:
                    titulo = "Join Products-Suppliers: seis productos de Germany";
                    var rep40 = await _context.Products
                        .Join(_context.Suppliers, p => p.SupplierId, s => s.SupplierId,
                            (p, s) => new
                            {
                                p.ProductName,
                                s.CompanyName,
                                s.City,
                                s.ContactTitle,
                                p.UnitPrice,
                                s.Country
                            })
                        .Where(x => x.Country == "Germany" && x.UnitPrice > 10)
                        .OrderBy(x => x.CompanyName)
                        .ThenByDescending(x => x.UnitPrice)
                        .Take(6)
                        .ToListAsync();
                    SetReporte(new[] { "Producto", "Proveedor", "Ciudad", "Cargo del contacto", "Precio" },
                        rep40.Select(x => new[]
                        {
                            x.ProductName,
                            x.CompanyName,
                            x.City ?? string.Empty,
                            x.ContactTitle ?? string.Empty,
                            F(x.UnitPrice)
                        }));
                    break;

                case 41:
                    titulo = "Join Orders-Customers: ocho pedidos más recientes";
                    var rep41 = await _context.Orders
                        .Join(_context.Customers, o => o.CustomerId, c => c.CustomerId,
                            (o, c) => new { o.OrderId, o.OrderDate, c.CompanyName, c.Country })
                        .OrderByDescending(x => x.OrderDate)
                        .ThenByDescending(x => x.OrderId)
                        .Take(8)
                        .ToListAsync();
                    SetReporte(new[] { "Pedido", "Fecha", "Cliente", "País" },
                        rep41.Select(x => new[]
                        {
                            x.OrderId.ToString(),
                            D(x.OrderDate),
                            x.CompanyName,
                            x.Country ?? string.Empty
                        }));
                    break;

                case 42:
                    titulo = "Join Orders-Shippers: diez pedidos con transportista";
                    var rep42 = await _context.Orders
                        .Where(o => o.ShipVia != null)
                        .Join(_context.Shippers, o => o.ShipVia, s => s.ShipperId,
                            (o, s) => new { o.OrderId, o.OrderDate, s.CompanyName, o.ShipCity })
                        .OrderByDescending(x => x.OrderDate)
                        .ThenByDescending(x => x.OrderId)
                        .Take(10)
                        .ToListAsync();
                    SetReporte(new[] { "Pedido", "Fecha", "Transportista", "Ciudad de destino" },
                        rep42.Select(x => new[]
                        {
                            x.OrderId.ToString(),
                            D(x.OrderDate),
                            x.CompanyName,
                            x.ShipCity ?? string.Empty
                        }));
                    break;

                case 43:
                    titulo = "Join Orders-Employees: siete pedidos más recientes";
                    var rep43 = await _context.Orders
                        .Where(o => o.EmployeeId != null)
                        .Join(_context.Employees, o => o.EmployeeId, e => e.EmployeeId,
                            (o, e) => new { o.OrderId, o.OrderDate, e.FirstName, e.LastName })
                        .OrderByDescending(x => x.OrderDate)
                        .ThenByDescending(x => x.OrderId)
                        .Take(7)
                        .ToListAsync();
                    SetReporte(new[] { "Pedido", "Fecha", "Nombre", "Apellido" },
                        rep43.Select(x => new[]
                        {
                            x.OrderId.ToString(),
                            D(x.OrderDate),
                            x.FirstName,
                            x.LastName
                        }));
                    break;

                case 44:
                    titulo = "Join OrderDetails-Products: ocho líneas con más unidades";
                    var rep44 = await _context.OrderDetails
                        .Join(_context.Products, od => od.ProductId, p => p.ProductId,
                            (od, p) => new { od.OrderId, p.ProductName, od.Quantity, od.UnitPrice })
                        .OrderByDescending(x => x.Quantity)
                        .ThenBy(x => x.OrderId)
                        .ThenBy(x => x.ProductName)
                        .Take(8)
                        .ToListAsync();
                    SetReporte(new[] { "Pedido", "Producto", "Cantidad", "Precio unitario" },
                        rep44.Select(x => new[]
                        {
                            x.OrderId.ToString(),
                            x.ProductName,
                            x.Quantity.ToString(),
                            F(x.UnitPrice)
                        }));
                    break;

                case 45:
                    titulo = "Join OrderDetails-Products: cinco productos más vendidos";
                    var rep45 = await _context.OrderDetails
                        .Join(_context.Products, od => od.ProductId, p => p.ProductId,
                            (od, p) => new { p.ProductId, p.ProductName, od.Quantity })
                        .GroupBy(x => new { x.ProductId, x.ProductName })
                        .Select(g => new
                        {
                            g.Key.ProductName,
                            Unidades = g.Sum(x => (int)x.Quantity)
                        })
                        .OrderByDescending(x => x.Unidades)
                        .ThenBy(x => x.ProductName)
                        .Take(5)
                        .ToListAsync();
                    SetReporte(new[] { "Producto", "Unidades vendidas" },
                        rep45.Select(x => new[] { x.ProductName, x.Unidades.ToString() }));
                    break;

                case 46:
                    titulo = "Join Orders-Customers: cinco clientes con más pedidos";
                    var rep46 = await _context.Orders
                        .Join(_context.Customers, o => o.CustomerId, c => c.CustomerId,
                            (o, c) => new { c.CompanyName })
                        .GroupBy(x => x.CompanyName)
                        .Select(g => new { Compania = g.Key, Pedidos = g.Count() })
                        .OrderByDescending(x => x.Pedidos)
                        .ThenBy(x => x.Compania)
                        .Take(5)
                        .ToListAsync();
                    SetReporte(new[] { "Cliente", "Total de pedidos" },
                        rep46.Select(x => new[] { x.Compania, x.Pedidos.ToString() }));
                    break;

                case 47:
                    titulo = "Join Products-Categories-Suppliers: siete Seafood";
                    var rep47 = await _context.Products
                        .Join(_context.Categories, p => p.CategoryId, c => c.CategoryId,
                            (p, c) => new { p, c })
                        .Join(_context.Suppliers, x => x.p.SupplierId, s => s.SupplierId,
                            (x, s) => new { x.p, x.c, s })
                        .Where(x => x.c.CategoryName == "Seafood")
                        .Select(x => new
                        {
                            x.p.ProductName,
                            x.c.CategoryName,
                            x.s.CompanyName,
                            x.s.Country,
                            x.p.UnitPrice
                        })
                        .OrderBy(x => x.Country)
                        .ThenByDescending(x => x.CompanyName)
                        .ThenByDescending(x => x.UnitPrice)
                        .Take(7)
                        .ToListAsync();
                    SetReporte(new[] { "Producto", "Categoría", "Proveedor", "País", "Precio" },
                        rep47.Select(x => new[]
                        {
                            x.ProductName,
                            x.CategoryName,
                            x.CompanyName,
                            x.Country ?? string.Empty,
                            F(x.UnitPrice)
                        }));
                    break;

                case 48:
                    titulo = "Join Orders-OrderDetails-Products: tres pedidos más recientes";
                    var ultimosPedidos = await _context.Orders
                        .OrderByDescending(o => o.OrderDate)
                        .ThenByDescending(o => o.OrderId)
                        .Take(3)
                        .Select(o => o.OrderId)
                        .ToListAsync();
                    var rep48 = await _context.Orders
                        .Where(o => ultimosPedidos.Contains(o.OrderId))
                        .Join(_context.OrderDetails, o => o.OrderId, od => od.OrderId,
                            (o, od) => new { o, od })
                        .Join(_context.Products, x => x.od.ProductId, p => p.ProductId,
                            (x, p) => new
                            {
                                x.o.OrderId,
                                x.o.OrderDate,
                                p.ProductName,
                                x.od.Quantity
                            })
                        .OrderByDescending(x => x.OrderDate)
                        .ThenByDescending(x => x.OrderId)
                        .ThenBy(x => x.ProductName)
                        .ToListAsync();
                    SetReporte(new[] { "Pedido", "Fecha", "Producto", "Cantidad" },
                        rep48.Select(x => new[]
                        {
                            x.OrderId.ToString(),
                            D(x.OrderDate),
                            x.ProductName,
                            x.Quantity.ToString()
                        }));
                    break;

                case 49:
                    titulo = "Join Customers-Orders-OrderDetails: cinco clientes con más unidades";
                    var rep49 = await _context.Customers
                        .Join(_context.Orders, c => c.CustomerId, o => o.CustomerId,
                            (c, o) => new { c.CompanyName, o.OrderId })
                        .Join(_context.OrderDetails, x => x.OrderId, od => od.OrderId,
                            (x, od) => new { x.CompanyName, od.Quantity })
                        .GroupBy(x => x.CompanyName)
                        .Select(g => new
                        {
                            Compania = g.Key,
                            Unidades = g.Sum(x => (int)x.Quantity)
                        })
                        .OrderByDescending(x => x.Unidades)
                        .ThenBy(x => x.Compania)
                        .Take(5)
                        .ToListAsync();
                    SetReporte(new[] { "Cliente", "Unidades compradas" },
                        rep49.Select(x => new[] { x.Compania, x.Unidades.ToString() }));
                    break;

                case 50:
                    titulo = "Reto integrador: producto más vendido y su mejor cliente";
                    var topProducto = await _context.OrderDetails
                        .GroupBy(od => od.ProductId)
                        .Select(g => new
                        {
                            ProductId = g.Key,
                            Unidades = g.Sum(x => (int)x.Quantity)
                        })
                        .OrderByDescending(x => x.Unidades)
                        .ThenBy(x => x.ProductId)
                        .FirstOrDefaultAsync();

                    if (topProducto != null)
                    {
                        var nombreProducto = await _context.Products
                            .Where(p => p.ProductId == topProducto.ProductId)
                            .Select(p => p.ProductName)
                            .FirstOrDefaultAsync() ?? string.Empty;

                        var topCliente = await _context.OrderDetails
                            .Where(od => od.ProductId == topProducto.ProductId)
                            .Join(_context.Orders, od => od.OrderId, o => o.OrderId,
                                (od, o) => new { od.Quantity, o.CustomerId })
                            .Join(_context.Customers, x => x.CustomerId, c => c.CustomerId,
                                (x, c) => new { c.CompanyName, x.Quantity })
                            .GroupBy(x => x.CompanyName)
                            .Select(g => new
                            {
                                Cliente = g.Key,
                                Unidades = g.Sum(x => (int)x.Quantity)
                            })
                            .OrderByDescending(x => x.Unidades)
                            .ThenBy(x => x.Cliente)
                            .FirstOrDefaultAsync();

                        SetReporte(new[] { "Producto", "Cliente", "Unidades adquiridas" },
                            new[]
                            {
                                new[]
                                {
                                    nombreProducto,
                                    topCliente?.Cliente ?? string.Empty,
                                    (topCliente?.Unidades ?? 0).ToString()
                                }
                            });

                        Indicador("Producto con más unidades vendidas", nombreProducto);
                        Indicador("Total de unidades del producto", topProducto.Unidades.ToString());
                        Indicador("Cliente con más unidades de ese producto",
                            topCliente?.Cliente ?? "Sin datos");
                        nota = "Paso 1: se agrupa OrderDetails por producto y se elige el de mayor suma de Quantity. Paso 2: para ese producto se unen OrderDetails, Orders y Customers, se agrupa por cliente y se elige el de mayor cantidad de unidades.";
                    }
                    break;

                case 51:
                    titulo = "Clientes y productos adquiridos: diez detalles más recientes";
                    var rep51 = await _context.Orders
                        .Join(_context.OrderDetails, o => o.OrderId, od => od.OrderId,
                            (o, od) => new { o, od })
                        .Join(_context.Customers, x => x.o.CustomerId, c => c.CustomerId,
                            (x, c) => new { x.o, x.od, c })
                        .Join(_context.Products, x => x.od.ProductId, p => p.ProductId,
                            (x, p) => new
                            {
                                x.o.OrderId,
                                x.o.OrderDate,
                                x.c.CompanyName,
                                p.ProductName,
                                x.od.Quantity
                            })
                        .OrderByDescending(x => x.OrderDate)
                        .ThenByDescending(x => x.OrderId)
                        .ThenBy(x => x.ProductName)
                        .Take(10)
                        .ToListAsync();
                    SetReporte(new[] { "Pedido", "Fecha", "Cliente", "Producto", "Cantidad" },
                        rep51.Select(x => new[]
                        {
                            x.OrderId.ToString(),
                            D(x.OrderDate),
                            x.CompanyName,
                            x.ProductName,
                            x.Quantity.ToString()
                        }));
                    break;

                case 52:
                    titulo = "Empleados responsables: diez detalles con más unidades";
                    var rep52 = await _context.Orders
                        .Join(_context.OrderDetails, o => o.OrderId, od => od.OrderId,
                            (o, od) => new { o, od })
                        .Join(_context.Employees, x => x.o.EmployeeId, e => e.EmployeeId,
                            (x, e) => new { x.o, x.od, e })
                        .Join(_context.Customers, x => x.o.CustomerId, c => c.CustomerId,
                            (x, c) => new { x.o, x.od, x.e, c })
                        .Select(x => new
                        {
                            x.o.OrderId,
                            Empleado = x.e.FirstName + " " + x.e.LastName,
                            x.c.CompanyName,
                            x.od.Quantity
                        })
                        .OrderByDescending(x => x.Quantity)
                        .ThenBy(x => x.OrderId)
                        .Take(10)
                        .ToListAsync();
                    SetReporte(new[] { "Pedido", "Empleado", "Cliente", "Unidades" },
                        rep52.Select(x => new[]
                        {
                            x.OrderId.ToString(),
                            x.Empleado,
                            x.CompanyName,
                            x.Quantity.ToString()
                        }));
                    break;

                case 53:
                    titulo = "Productos, categorías y proveedores: diez detalles de mayor importe";
                    var rep53 = await _context.OrderDetails
                        .Join(_context.Products, od => od.ProductId, p => p.ProductId,
                            (od, p) => new { od, p })
                        .Join(_context.Categories, x => x.p.CategoryId, c => c.CategoryId,
                            (x, c) => new { x.od, x.p, c })
                        .Join(_context.Suppliers, x => x.p.SupplierId, s => s.SupplierId,
                            (x, s) => new { x.od, x.p, x.c, s })
                        .Select(x => new
                        {
                            x.od.OrderId,
                            x.p.ProductName,
                            x.c.CategoryName,
                            x.s.CompanyName,
                            Importe = x.od.UnitPrice * (decimal)x.od.Quantity * (1m - x.od.Discount)
                        })
                        .OrderByDescending(x => x.Importe)
                        .ThenBy(x => x.OrderId)
                        .ThenBy(x => x.ProductName)
                        .Take(10)
                        .ToListAsync();
                    SetReporte(new[] { "Pedido", "Producto", "Categoría", "Proveedor", "Importe" },
                        rep53.Select(x => new[]
                        {
                            x.OrderId.ToString(),
                            x.ProductName,
                            x.CategoryName,
                            x.CompanyName,
                            F(x.Importe)
                        }));
                    break;

                case 54:
                    titulo = "Clientes, empleados y transportistas: diez fletes más altos";
                    var rep54 = await _context.Orders
                        .Join(_context.Customers, o => o.CustomerId, c => c.CustomerId,
                            (o, c) => new { o, c })
                        .Join(_context.Employees, x => x.o.EmployeeId, e => e.EmployeeId,
                            (x, e) => new { x.o, x.c, e })
                        .Join(_context.Shippers, x => x.o.ShipVia, s => s.ShipperId,
                            (x, s) => new { x.o, x.c, x.e, s })
                        .Select(x => new
                        {
                            x.o.OrderId,
                            x.c.CompanyName,
                            Empleado = x.e.FirstName + " " + x.e.LastName,
                            Transportista = x.s.CompanyName,
                            x.o.Freight
                        })
                        .OrderByDescending(x => x.Freight)
                        .ThenBy(x => x.OrderId)
                        .Take(10)
                        .ToListAsync();
                    SetReporte(new[] { "Pedido", "Cliente", "Empleado", "Transportista", "Flete" },
                        rep54.Select(x => new[]
                        {
                            x.OrderId.ToString(),
                            x.CompanyName,
                            x.Empleado,
                            x.Transportista,
                            F(x.Freight)
                        }));
                    break;

                case 55:
                    titulo = "Proveedores con más unidades vendidas";
                    var rep55 = await _context.OrderDetails
                        .Join(_context.Products, od => od.ProductId, p => p.ProductId,
                            (od, p) => new { od, p })
                        .Join(_context.Suppliers, x => x.p.SupplierId, s => s.SupplierId,
                            (x, s) => new { x.od, x.p, s })
                        .Join(_context.Categories, x => x.p.CategoryId, c => c.CategoryId,
                            (x, c) => new { x.od, x.s, c })
                        .GroupBy(x => x.s.CompanyName)
                        .Select(g => new
                        {
                            Proveedor = g.Key,
                            Unidades = g.Sum(x => (int)x.od.Quantity)
                        })
                        .OrderByDescending(x => x.Unidades)
                        .ThenBy(x => x.Proveedor)
                        .Take(5)
                        .ToListAsync();
                    SetReporte(new[] { "Proveedor", "Unidades vendidas" },
                        rep55.Select(x => new[] { x.Proveedor, x.Unidades.ToString() }));
                    break;
            }

            ViewBag.Ejercicio = numero.ToString("00");
            ViewBag.Titulo = titulo;
            ViewBag.Conteo = productos.Count > 0 ? productos.Count : filas.Count;
            ViewBag.ConteoReporte = filas.Count;
            ViewBag.Indicadores = indicadores;
            ViewBag.Columnas = columnas;
            ViewBag.Filas = filas;
            ViewBag.Nota = nota;

            return View(productos);
        }
    }
}
