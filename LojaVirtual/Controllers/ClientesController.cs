using LojaVirtual.Data;
using LojaVirtual.Models;
using LojaVirtual.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LojaVirtual.Controllers
{
    public class ClientesController : Controller
    {
        private readonly AppDbContext _context;

        public ClientesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Clientes
        public async Task<IActionResult> Index()
        {
            return View(await _context.Clientes.ToListAsync());
        }

        // GET: Clientes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cliente = await _context.Clientes
                .FirstOrDefaultAsync(m => m.Id == id);
            if (cliente == null)
            {
                return NotFound();
            }

            return View(cliente);
        }

        // GET: Clientes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Clientes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nome,Email")] Cliente cliente)
        {
            Console.WriteLine("Create POST chamado"); // log para depuração

            if (ModelState.IsValid)
            {
                _context.Add(cliente);
                await _context.SaveChangesAsync();
                Console.WriteLine($"Cliente criado: {cliente.Nome} ({cliente.Email})"); // log do cliente
                return RedirectToAction(nameof(Index));
            }

            return View(cliente);
        }

        // GET: Clientes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null)
            {
                return NotFound();
            }
            return View(cliente);
        }

        // POST: Clientes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nome,Email")] Cliente cliente)
        {
            if (id != cliente.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cliente);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ClienteExists(cliente.Id))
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
            return View(cliente);
        }

        // GET: Clientes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cliente = await _context.Clientes
                .FirstOrDefaultAsync(m => m.Id == id);
            if (cliente == null)
            {
                return NotFound();
            }

            return View(cliente);
        }

        // POST: Clientes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente != null)
            {
                _context.Clientes.Remove(cliente);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ClienteExists(int id)
        {
            return _context.Clientes.Any(e => e.Id == id);
        }

        // Consulta 1:Produtos por Clientes 
        public IActionResult ProdutosPorCliente()
        {
            var consulta = _context.Clientes
                .Select(c => new ProdutosPorClienteVM
                {
                    Cliente = c.Nome,
                    Produtos = _context.Produtos
                                .Where(p => p.ClienteId == c.Id)
                                .Select(p => p.Nome!)
                                .ToList()
                })
                .ToList();

            return View(consulta);
        }

        // Consulta 2: Quantidade de produtos por cliente (group by)
        public IActionResult QuantidadeProdutosPorCliente()
        {
            var consulta = _context.Produtos
                .GroupBy(p => p.ClienteId)
                .Select(g => new QuantidadeProdutosPorClienteVM
                {
                    ClienteId = g.Key,
                    ClienteNome = _context.Clientes
                                    .Where(c => c.Id == g.Key)
                                    .Select(c => c.Nome)
                                    .FirstOrDefault(),
                    QuantidadeProdutos = g.Count()
                })
                .OrderByDescending(x => x.QuantidadeProdutos)
                .ToList();

            return View(consulta);
        }

        // Consulta 3: Clientes com produtos acima de 50 (where + having)
        public IActionResult ClientesProdutosCaros()
        {
            var consulta = _context.Produtos
                .Where(p => p.Preco > 50)                 // WHERE
                .GroupBy(p => p.ClienteId)
                .Where(g => g.Count() > 1)                // HAVING
                .Select(g => new ClientesProdutosCarosVM
                {
                    ClienteId = g.Key,
                    ClienteNome = _context.Clientes
                                    .Where(c => c.Id == g.Key)
                                    .Select(c => c.Nome)
                                    .FirstOrDefault(),
                    QuantidadeProdutosCaros = g.Count()
                })
                .OrderByDescending(x => x.QuantidadeProdutosCaros)
                .ToList();

            return View(consulta);
        }

    }
}
