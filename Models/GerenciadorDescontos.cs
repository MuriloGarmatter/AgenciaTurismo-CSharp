namespace GerenciamentoAgenciaTurismo.Models
{
    public class GerenciadorDescontos
    {
        public decimal CalculadorDesconto10PorCento(decimal preco) 
        {
            return preco * 0.90m;
        }
    }
}
