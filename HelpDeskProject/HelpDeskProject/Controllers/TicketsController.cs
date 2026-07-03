using HelpDeskProject.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace HelpDeskProject.Controllers
{
    [Authorize] //Requiere que el usuario este autenticado para acceder a las acciones del controlador
    public class TicketsController : Controller
    {
        private readonly ApplicationDbContext _context;

        //Inyeccion de dependencias para el contexto de la base de datos
        public TicketsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index() 
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if(User.IsInRole("Admin"))
            {
                var allTickets = await _context.Tickets.ToListAsync();
                return View(allTickets);
            }

            var ticketList = await _context.Tickets.Where(t => t.UserId == userId).ToListAsync();
            return View(ticketList);
        }

        public IActionResult Create()
        {
            return View();
        }

        //Procesar los cambios (POST)
        [HttpPost]
        [ValidateAntiForgeryToken] //Usar cuando regosemos un formulario para evitar ataques CSRF
        public async Task<IActionResult> Create(Models.Ticket ticket)
        {
            if (ModelState.IsValid)
            {
                ticket.UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                _context.Add(ticket);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(ticket);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var ticket = await _context.Tickets.FindAsync(id);
            if (ticket == null)
            {
                return NotFound();
            }
            return View(ticket);
        }

        [HttpPost]
        [ValidateAntiForgeryToken] //Usar cuando regosemos un formulario para evitar ataques CSRF
        public async Task<IActionResult> Edit(int? id,Models.Ticket ticket)
        {
            if(id != ticket.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(ticket);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException ex)
                {
                    if (!_context.Tickets.Any(e => e.Id == ticket.Id)) return NotFound();
                    else throw;
                }

                return RedirectToAction(nameof(Index));
            }

            return View(ticket);
        }
    }
}
