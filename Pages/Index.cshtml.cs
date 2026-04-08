using GerenciamentoAgenciaTurismo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;

namespace GerenciamentoAgenciaTurismo.Pages
{
    public class IndexModel : PageModel
    {
        [BindProperty]
        public decimal ValorEntrada { get; set; }
        public decimal? ValorComDesconto { get; set; }
        public void OnGet()
        {
            var servicoLog = new ServicoDeLog();
            var gerenciadorReservas = new GerenciadorDeReservas();

            gerenciadorReservas.OnReservaCriada += servicoLog.LogToConsole;
            gerenciadorReservas.OnReservaCriada += servicoLog.LogToMemory;
            gerenciadorReservas.OnReservaCriada += servicoLog.LogToFile;

            var minhaReserva = new Reserva
            {
                Id = 1,
                ClienteId = 105,
                PacoteTuristicoId = 42,
                DataReserva = DateTime.Now
            };

            gerenciadorReservas.EfetuarReserva(minhaReserva);

            var pacote = new PacoteTuristico
            {
                Id = 1,
                Titulo = "Pacote Nordeste",
                CapacidadeMaxima = 2
            };

            var reservas = new List<Reserva>
            {
                new Reserva { Id = 1, PacoteTuristicoId = 1 },
                new Reserva { Id = 2, PacoteTuristicoId = 1 },
                new Reserva { Id = 3, PacoteTuristicoId = 1 }
            };

            var reserva = new Reserva();

            reserva.CapacityReached += mensagem => Console.WriteLine(mensagem);

            reserva.VerificarCapacidade(reservas, pacote);
        }

        public void OnPost()
        {
            var gerenciador = new GerenciadorDescontos();

            CalculateDelegate delegateDesconto = gerenciador.CalculadorDesconto10PorCento;

            ValorComDesconto = delegateDesconto(ValorEntrada);
        }
    }
}