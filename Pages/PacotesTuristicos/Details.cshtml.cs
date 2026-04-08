using GerenciamentoAgenciaTurismo.Data;
using GerenciamentoAgenciaTurismo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GerenciamentoAgenciaTurismo.Pages_PacotesTuristicos
{
    [Authorize]
    public class DetailsModel : PageModel
    {
        private readonly GerenciamentoAgenciaTurismo.Data.GerenciamentoAgenciaTurismoContext _context;

        public DetailsModel(GerenciamentoAgenciaTurismo.Data.GerenciamentoAgenciaTurismoContext context)
        {
            _context = context;
        }

        public PacoteTuristico PacoteTuristico { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pacoteturistico = await _context.PacotesTuristicos
                .Include(p => p.CidadesDestino) 
                .FirstOrDefaultAsync(m => m.Id == id);

            if (pacoteturistico == null)
            {
                return NotFound();
            }
            else
            {
                PacoteTuristico = pacoteturistico;
            }
            return Page();
        }
    }
}