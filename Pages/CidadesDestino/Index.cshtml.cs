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
    public class IndexModel : PageModel
    {
        private readonly GerenciamentoAgenciaTurismo.Data.GerenciamentoAgenciaTurismoContext _context;

        public IndexModel(GerenciamentoAgenciaTurismo.Data.GerenciamentoAgenciaTurismoContext context)
        {
            _context = context;
        }

        public IList<CidadeDestino> CidadeDestino { get;set; } = default!;

        public async Task OnGetAsync()
        {

            CidadeDestino = await _context.CidadesDestino
                .Include(c => c.Pais)
                .ToListAsync();
        }
    }
}
