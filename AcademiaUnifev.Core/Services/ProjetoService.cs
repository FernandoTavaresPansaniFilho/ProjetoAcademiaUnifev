using System;
using System.Collections.Generic;
using System.Linq;
using AcademiaUnifev.Core.Models;

namespace AcademiaUnifev.Core.Services
{
    public class ProjetoService
    {
        private readonly List<Projeto> _projetos;
        private int _nextProjetoId = 1;
        private int _nextTarefaId = 1;

        public ProjetoService()
        {
            _projetos = new List<Projeto>();
        }

        // ── Projetos ──────────────────────────────────────────────────────────

        public List<Projeto> ObterTodos()
        {
            return _projetos.ToList();
        }

        public Projeto ObterPorId(int id)
        {
            return _projetos.FirstOrDefault(p => p.Id == id);
        }

        public void Adicionar(Projeto projeto)
        {
            if (projeto == null) throw new ArgumentNullException("projeto");
            if (string.IsNullOrWhiteSpace(projeto.Nome))
                throw new ArgumentException("O nome do projeto é obrigatório.");

            projeto.Id = _nextProjetoId++;
            _projetos.Add(projeto);
        }

        public void Atualizar(Projeto projeto)
        {
            if (projeto == null) throw new ArgumentNullException("projeto");

            int index = _projetos.FindIndex(p => p.Id == projeto.Id);
            if (index < 0) throw new InvalidOperationException("Projeto não encontrado.");

            _projetos[index] = projeto;
        }

        public void Remover(int id)
        {
            int removidos = _projetos.RemoveAll(p => p.Id == id);
            if (removidos == 0) throw new InvalidOperationException("Projeto não encontrado.");
        }

        // ── Tarefas ───────────────────────────────────────────────────────────

        public void AdicionarTarefa(int projetoId, Tarefa tarefa)
        {
            Projeto projeto = ObterPorId(projetoId);
            if (projeto == null) throw new InvalidOperationException("Projeto não encontrado.");
            if (tarefa == null) throw new ArgumentNullException("tarefa");
            if (string.IsNullOrWhiteSpace(tarefa.Titulo))
                throw new ArgumentException("O título da tarefa é obrigatório.");

            tarefa.Id = _nextTarefaId++;
            tarefa.ProjetoId = projetoId;
            projeto.Tarefas.Add(tarefa);
        }

        public void ConcluirTarefa(int projetoId, int tarefaId)
        {
            Projeto projeto = ObterPorId(projetoId);
            if (projeto == null) throw new InvalidOperationException("Projeto não encontrado.");

            Tarefa tarefa = projeto.Tarefas.FirstOrDefault(t => t.Id == tarefaId);
            if (tarefa == null) throw new InvalidOperationException("Tarefa não encontrada.");

            tarefa.Concluida = true;
            tarefa.DataConclusao = DateTime.Now;
        }

        public void RemoverTarefa(int projetoId, int tarefaId)
        {
            Projeto projeto = ObterPorId(projetoId);
            if (projeto == null) throw new InvalidOperationException("Projeto não encontrado.");

            int removidos = projeto.Tarefas.RemoveAll(t => t.Id == tarefaId);
            if (removidos == 0) throw new InvalidOperationException("Tarefa não encontrada.");
        }

        // ── Estatísticas ──────────────────────────────────────────────────────

        public int TotalProjetos() => _projetos.Count;

        public int ProjetosEmAndamento() =>
            _projetos.Count(p => p.Status == StatusProjeto.EmAndamento);

        public int ProjetosConcluidos() =>
            _projetos.Count(p => p.Status == StatusProjeto.Concluido);
    }
}
