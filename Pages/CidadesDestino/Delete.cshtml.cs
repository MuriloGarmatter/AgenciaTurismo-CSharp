using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using GerenciamentoAgenciaTurismo.Data;
using GerenciamentoAgenciaTurismo.Models;

namespace GerenciamentoAgenciaTurismo.Pages_CidadesDestino
{
    public class DeleteModel : PageModel
    {
        private readonly GerenciamentoAgenciaTurismo.Data.GerenciamentoAgenciaTurismoContext _context;

        public DeleteModel(GerenciamentoAgenciaTurismo.Data.GerenciamentoAgenciaTurismoContext context)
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
            else
            {
                CidadeDestino = cidadedestino;
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cidadedestino = await _context.CidadesDestino.FindAsync(id);
            if (cidadedestino != null)
            {
                CidadeDestino = cidadedestino;
                _context.CidadesDestino.Remove(CidadeDestino);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
