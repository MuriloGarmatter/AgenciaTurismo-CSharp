namespace GerenciamentoAgenciaTurismo.Models
{
    public class PacoteTuristico
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public DateTime DataInicio { get; set; }
        public int CapacidadeMaxima { get; set; }
        public decimal Preco { get; set; }

        public bool IsDeleted { get; set; } = false;

        public List<Reserva> Reservas { get; set; } = new List<Reserva>();

        public List<CidadeDestino> CidadesDestino { get; set; } = new();

    }

}
