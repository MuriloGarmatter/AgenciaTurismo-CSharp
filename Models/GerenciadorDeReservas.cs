using System;

namespace GerenciamentoAgenciaTurismo.Models
{
    public class GerenciadorDeReservas
    {
        public event Action<string> OnReservaCriada;

        public void EfetuarReserva(Reserva novaReserva)
        {
            string mensagem = $"Reserva do cliente {novaReserva.ClienteId} para o Pacote {novaReserva.PacoteTuristicoId} efetuada com sucesso!";

            OnReservaCriada?.Invoke(mensagem);
        }
    }
}