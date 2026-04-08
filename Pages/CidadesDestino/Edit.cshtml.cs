using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GerenciamentoAgenciaTurismo.Data;
using GerenciamentoAgenciaTurismo.Models;

namespace GerenciamentoAgenciaTurismo.Pages_CidadesDestino
{
    public class EditModel : PageModel
    {
        private readonly GerenciamentoAgenciaTurismo.Data.GerenciamentoAgenciaTurismoContext _context;

        public EditModel(GerenciamentoAgenciaTurismo.Data.GerenciamentoAgenciaTurismoContext context)
        {
            _context = context;
        }

        [BindProperty]
        public CidadeDestino CidadeDestino { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cidadedestino = await _context.CidadesDestino.FirstOrDefaultAsync(m => m.Id == id);
            if (cidadedestino == null)
            {
                return NotFound();
            }
            CidadeDestino = cidadedestino;

            ViewData["PaisDestinoId"] = new SelectList(_context.PaisesDestino, "Id", "Nome");

            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {

            ModelState.Remove("CidadeDestino.Pais");

            if (!ModelState.IsValid)
            {
                ViewData["PaisDestinoId"] = new SelectList(_context.PaisesDestino, "Id", "Nome");
                return Page();
            }

            var cidadeParaAtualizar = await _context.CidadesDestino.FindAsync(CidadeDestino.Id);

            if (cidadeParaAtualizar == null)
            {
                return NotFound();
            }

            cidadeParaAtualizar.Nome = CidadeDestino.Nome;
            cidadeParaAtualizar.PaisDestinoId = CidadeDestino.PaisDestinoId;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CidadeDestinoExists(CidadeDestino.Id)) return NotFound();
                else throw;
            }

            return RedirectToPage("./Index");
        }
        private bool CidadeDestinoExists(int id)
        {
            return _context.CidadesDestino.Any(e => e.Id == id);
        }
    }
}
