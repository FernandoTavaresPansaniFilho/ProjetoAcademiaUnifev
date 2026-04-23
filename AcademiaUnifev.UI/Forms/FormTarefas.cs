using System;
using System.Windows.Forms;
using AcademiaUnifev.Core.Models;
using AcademiaUnifev.Core.Services;

namespace AcademiaUnifev.UI.Forms
{
    public partial class FormTarefas : Form
    {
        private readonly ProjetoService _service;
        private readonly Projeto _projeto;

        public FormTarefas(Projeto projeto, ProjetoService service)
        {
            InitializeComponent();
            _service = service;
            _projeto = projeto;

            lblProjeto.Text = $"Projeto: {projeto.Nome}";
            CarregarTarefas();
        }

        private void CarregarTarefas()
        {
            listViewTarefas.Items.Clear();

            foreach (Tarefa t in _projeto.Tarefas)
            {
                ListViewItem item = new ListViewItem(t.Id.ToString());
                item.SubItems.Add(t.Titulo);
                item.SubItems.Add(t.Descricao ?? "—");
                item.SubItems.Add(t.Responsavel ?? "—");
                item.SubItems.Add(t.DataCriacao.ToShortDateString());
                item.SubItems.Add(t.StatusTexto);
                item.Tag = t;

                if (t.Concluida)
                    item.ForeColor = System.Drawing.Color.Gray;

                listViewTarefas.Items.Add(item);
            }

            lblProgresso.Text = $"Progresso: {_projeto.TarefasConcluidas}/{_projeto.TotalTarefas} tarefas " +
                                $"({_projeto.PercentualConcluido}%)";
        }

        private void btnNovaTarefa_Click(object sender, EventArgs e)
        {
            string titulo = Microsoft.VisualBasic.Interaction.InputBox(
                "Digite o título da tarefa:", "Nova Tarefa", string.Empty);

            if (string.IsNullOrWhiteSpace(titulo)) return;

            string descricao = Microsoft.VisualBasic.Interaction.InputBox(
                "Digite a descrição (opcional):", "Nova Tarefa", string.Empty);

            string responsavel = Microsoft.VisualBasic.Interaction.InputBox(
                "Responsável pela tarefa (opcional):", "Nova Tarefa", string.Empty);

            Tarefa tarefa = new Tarefa
            {
                Titulo = titulo.Trim(),
                Descricao = descricao.Trim(),
                Responsavel = responsavel.Trim()
            };

            try
            {
                _service.AdicionarTarefa(_projeto.Id, tarefa);
                CarregarTarefas();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao adicionar tarefa: {ex.Message}", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnConcluirTarefa_Click(object sender, EventArgs e)
        {
            Tarefa selecionada = ObterTarefaSelecionada();
            if (selecionada == null) return;

            if (selecionada.Concluida)
            {
                MessageBox.Show("Esta tarefa já está concluída.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                _service.ConcluirTarefa(_projeto.Id, selecionada.Id);
                CarregarTarefas();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao concluir tarefa: {ex.Message}", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExcluirTarefa_Click(object sender, EventArgs e)
        {
            Tarefa selecionada = ObterTarefaSelecionada();
            if (selecionada == null) return;

            DialogResult confirma = MessageBox.Show(
                $"Deseja excluir a tarefa \"{selecionada.Titulo}\"?",
                "Confirmar exclusão",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirma == DialogResult.Yes)
            {
                try
                {
                    _service.RemoverTarefa(_projeto.Id, selecionada.Id);
                    CarregarTarefas();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erro ao excluir tarefa: {ex.Message}", "Erro",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private Tarefa ObterTarefaSelecionada()
        {
            if (listViewTarefas.SelectedItems.Count == 0)
            {
                MessageBox.Show("Selecione uma tarefa na lista.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return null;
            }
            return listViewTarefas.SelectedItems[0].Tag as Tarefa;
        }
    }
}
