using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using GerenciamentoAgenciaTurismo.Models;
using GerenciamentoAgenciaTurismo.Data;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

namespace GerenciamentoAgenciaTurismo.Pages
{
    public class CreateReservaModel : PageModel
    {
        private readonly GerenciamentoAgenciaTurismoContext _context;

        public CreateReservaModel(GerenciamentoAgenciaTurismoContext context)
        {
            _context = context;
        }

        [BindProperty]
        public ReservaInputModel ReservaInput { get; set; }

        public List<PacoteTuristico> PacotesDisponiveis { get; set; }

        public async Task OnGetAsync()
        {
            await CarregarPacotes();
        }

        private async Task CarregarPacotes()
        {
            PacotesDisponiveis = await _context.PacotesTuristicos
                .Include(p => p.Reservas) 
                .Include(p => p.CidadesDestino)
                    .ThenInclude(c => c.Pais) 
                .Where(p => !p.IsDeleted && p.DataInicio > DateTime.Now)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await CarregarPacotes();
                return Page();
            }

            var pacote = await _context.PacotesTuristicos
                .Include(p => p.Reservas)
                .FirstOrDefaultAsync(p => p.Id == ReservaInput.PacoteId);

            if (pacote == null)
            {
                ModelState.AddModelError("", "Pacote não encontrado.");
                await CarregarPacotes();
                return Page();
            }

            if (pacote.DataInicio <= DateTime.Now)
            {
                ModelState.AddModelError("", "Não é possível reservar pacotes com data passada.");
                await CarregarPacotes();
                return Page();
            }

            var totalReservas = await _context.Reservas
                .CountAsync(r => r.PacoteTuristicoId == pacote.Id && !r.IsDeleted);

            if (totalReservas >= pacote.CapacidadeMaxima)
            {
                ModelState.AddModelError("", "Este pacote já atingiu o limite de participantes.");
                await CarregarPacotes();
                return Page();
            }

            var cliente = await _context.Clientes
                .FirstOrDefaultAsync(c => c.Nome == ReservaInput.NomeCliente);

            if (cliente == null)
            {
                cliente = new Cliente
                {
                    Nome = ReservaInput.NomeCliente,
                    Email = ReservaInput.EmailCliente 
                };
                _context.Clientes.Add(cliente);
            }

            var jaReservado = await _context.Reservas.AnyAsync(r =>
                r.Cliente.Nome == ReservaInput.NomeCliente &&
                r.PacoteTuristicoId == pacote.Id &&
                !r.IsDeleted);

            if (jaReservado)
            {
                ModelState.AddModelError("", "Este cliente já possui uma reserva confirmada para este pacote.");
                await CarregarPacotes();
                return Page();
            }

            var novaReserva = new Reserva
            {
                Cliente = cliente,
                PacoteTuristicoId = ReservaInput.PacoteId,
                DataReserva = DateTime.Now
            };

            _context.Reservas.Add(novaReserva);
            await _context.SaveChangesAsync();

            return RedirectToPage("/Index");
        }
    }

    public class ReservaInputModel
    {
        [Required(ErrorMessage = "Nome do cliente é obrigatório")]
        [MinLength(3, ErrorMessage = "O nome deve ter pelo menos 3 caracteres")]
        public string NomeCliente { get; set; }

        [Required(ErrorMessage = "E-mail é obrigatório")]
        [EmailAddress(ErrorMessage = "E-mail inválido")]
        public string EmailCliente { get; set; }

        [Required(ErrorMessage = "Informe o ID do Pacote")]
        public int PacoteId { get; set; }
    }
}