namespace GerenciamentoAgenciaTurismo.Models
{
    public class ServicoDeLog
    {
        public List<string> HistoricoEmMemoria { get; set; } = new List<string>();

        public void LogToConsole(string mensagem) 
        {
            Console.WriteLine($"[CONSOLE LOG]: {mensagem}");
        }

        public void LogToMemory(string mensagem) 
        {
            HistoricoEmMemoria.Add(mensagem);

            Console.WriteLine($"[MEMORY LOG] Log adicionado à memória. Total de logs guardados: {HistoricoEmMemoria.Count}");
        }

        public void LogToFile(string mensagem)
        {
            Console.WriteLine($"[FILE LOG]:Simulando gravação no arquivo logs.txt -> {mensagem}");
        }
    }
}
