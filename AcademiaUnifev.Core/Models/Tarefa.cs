using System;

namespace AcademiaUnifev.Core.Models
{
    public class Tarefa
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Descricao { get; set; }
        public string Responsavel { get; set; }
        public bool Concluida { get; set; }
        public DateTime DataCriacao { get; set; }
        public DateTime? DataConclusao { get; set; }
        public int ProjetoId { get; set; }

        public Tarefa()
        {
            DataCriacao = DateTime.Now;
            Concluida = false;
        }

        public string StatusTexto => Concluida ? "Concluída" : "Pendente";
    }
}
