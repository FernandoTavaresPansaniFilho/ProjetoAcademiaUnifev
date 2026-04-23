using System;
using System.Collections.Generic;

namespace AcademiaUnifev.Core.Models
{
    public class Projeto
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }
        public string Responsavel { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime? DataFim { get; set; }
        public StatusProjeto Status { get; set; }
        public List<Tarefa> Tarefas { get; set; }

        public Projeto()
        {
            Tarefas = new List<Tarefa>();
            DataInicio = DateTime.Today;
            Status = StatusProjeto.Pendente;
        }

        public int TotalTarefas => Tarefas.Count;
        public int TarefasConcluidas => Tarefas.FindAll(t => t.Concluida).Count;
        public double PercentualConcluido =>
            TotalTarefas == 0 ? 0 : Math.Round((double)TarefasConcluidas / TotalTarefas * 100, 1);
    }
}
