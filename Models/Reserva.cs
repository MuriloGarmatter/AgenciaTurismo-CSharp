using System;

namespace GerenciamentoAgenciaTurismo.Models
{
    public class Reserva
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; }
        public int PacoteTuristicoId { get; set; }
        public PacoteTuristico PacoteTuristico { get; set; }
        public DateTime DataReserva { get; set; }
        public bool IsDeleted { get; set; } = false;

        public event Action<string> CapacityReached;

        public void VerificarCapacidade(List<Reserva> reservasDoPacote, PacoteTuristico pacote)
        {
            if (reservasDoPacote.Count > pacote.CapacidadeMaxima)
            {
                CapacityReached?.Invoke(
                    $"Capacidade excedida para o pacote {pacote.Titulo}"
                );
            }
        }
    }
}