using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;

namespace GerenciamentoAgenciaTurismo.Pages
{
    public class SimuladorModel : PageModel
    {
        [BindProperty]
        public int QuantidadeParticipantes { get; set; }

        [BindProperty]
        public decimal PrecoPacote { get; set; }

        public decimal? ValorTotalReserva { get; set; }

        public void OnGet()
        {
        }

        public void OnPost()
        {
            Func<int, decimal, decimal> calcularTotal = (quantidade, preco) => quantidade * preco;

            ValorTotalReserva = calcularTotal(QuantidadeParticipantes, PrecoPacote);
        }


    }
}