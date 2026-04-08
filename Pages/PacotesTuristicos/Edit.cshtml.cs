using GerenciamentoAgenciaTurismo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GerenciamentoAgenciaTurismo.Pages_PacotesTuristicos
{
    [Authorize]
    public class EditModel : PageModel
    {
        private readonly GerenciamentoAgenciaTurismo.Data.GerenciamentoAgenciaTurismoContext _context;

        public EditModel(GerenciamentoAgenciaTurismo.Data.GerenciamentoAgenciaTurismoContext context)
        {
            _context = context;
        }

        [BindProperty]
        public PacoteTuristico PacoteTuristico { get; set; } = default!;

        [BindProperty]
        public int[] SelectedCidadesIds { get; set; }

        public MultiSelectList CidadesOptions { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();

            var pacoteturistico = await _context.PacotesTuristicos
                .Include(p => p.CidadesDestino)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (pacoteturistico == null) return NotFound();

            PacoteTuristico = pacoteturistico;

            SelectedCidadesIds = pacoteturistico.CidadesDestino.Select(c => c.Id).ToArray();

            await PopularCidadesDropDownList();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await PopularCidadesDropDownList();
                return Page();
            }

            var pacoteParaAtualizar = await _context.PacotesTuristicos
                .Include(p => p.CidadesDestino)
                .FirstOrDefaultAsync(p => p.Id == PacoteTuristico.Id);

            if (pacoteParaAtualizar == null) return NotFound();

            pacoteParaAtualizar.Titulo = PacoteTuristico.Titulo;
            pacoteParaAtualizar.DataInicio = PacoteTuristico.DataInicio;
            pacoteParaAtualizar.CapacidadeMaxima = PacoteTuristico.CapacidadeMaxima;
            pacoteParaAtualizar.Preco = PacoteTuristico.Preco;

            pacoteParaAtualizar.CidadesDestino.Clear();
            if (SelectedCidadesIds != null)
            {
                foreach (var cidadeId in SelectedCidadesIds)
                {
                    var cidade = await _context.CidadesDestino.FindAsync(cidadeId);
                    if (cidade != null) pacoteParaAtualizar.CidadesDestino.Add(cidade);
                }
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PacoteTuristicoExists(PacoteTuristico.Id)) return NotFound();
                else throw;
            }

            return RedirectToPage("./Index");
        }

        private async Task PopularCidadesDropDownList()
        {
            var cidades = await _context.CidadesDestino
                .Include(c => c.Pais)
                .OrderBy(c => c.Nome)
                .ToListAsync();

            var listaFormatada = cidades.Select(c => new
            {
                Id = c.Id,
                TextoExibicao = $"{c.Nome}, {c.Pais?.Nome ?? "País não cadastrado"}"
            });

            CidadesOptions = new MultiSelectList(listaFormatada, "Id", "TextoExibicao", SelectedCidadesIds);
        }

        private bool PacoteTuristicoExists(int id) => _context.PacotesTuristicos.Any(e => e.Id == id);
    }
}