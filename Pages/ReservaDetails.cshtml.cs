using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using GerenciamentoAgenciaTurismo.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GerenciamentoAgenciaTurismo.Pages
{
    public class ReservaDetailsModel : PageModel
    {
        public Reserva Reserva { get; set; }

        public void OnGet(int id)
        {
            var reservas = new List<Reserva>
            {
                new Reserva
                {
                    Id = 1,
                    Cliente = new Cliente { Nome = "João Silva" },
                    PacoteTuristico = new PacoteTuristico { Titulo = "Viagem Nordeste" },
                    DataReserva = DateTime.Now
                },
                new Reserva
                {
                    Id = 2,
                    Cliente = new Cliente { Nome = "Maria Souza" },
                    PacoteTuristico = new PacoteTuristico { Titulo = "Europa 2026" },
                    DataReserva = DateTime.Now
                }
            };

            Reserva = reservas.FirstOrDefault(r => r.Id == id);
        }
    }
}