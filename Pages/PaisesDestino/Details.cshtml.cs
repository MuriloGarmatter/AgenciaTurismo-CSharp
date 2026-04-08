using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using GerenciamentoAgenciaTurismo.Data;
using GerenciamentoAgenciaTurismo.Models;

namespace GerenciamentoAgenciaTurismo.Pages_PaisesDestino
{
    public class DetailsModel : PageModel
    {
        private readonly GerenciamentoAgenciaTurismo.Data.GerenciamentoAgenciaTurismoContext _context;

        public DetailsModel(GerenciamentoAgenciaTurismo.Data.GerenciamentoAgenciaTurismoContext context)
        {
            _context = context;
        }

        public PaisDestino PaisDestino { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var paisdestino = await _context.PaisesDestino.FirstOrDefaultAsync(m => m.Id == id);
            if (paisdestino == null)
            {
                return NotFound();
            }
            else
            {
                PaisDestino = paisdestino;
            }
            return Page();
        }
    }
}
