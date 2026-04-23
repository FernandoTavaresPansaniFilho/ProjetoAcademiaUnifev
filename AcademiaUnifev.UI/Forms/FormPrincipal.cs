using System;
using System.Windows.Forms;
using AcademiaUnifev.Core.Models;
using AcademiaUnifev.Core.Services;

namespace AcademiaUnifev.UI.Forms
{
    public partial class FormPrincipal : Form
    {
        private readonly ProjetoService _service;

        public FormPrincipal()
        {
            InitializeComponent();
            _service = new ProjetoService();
            CarregarProjetos();
            AtualizarEstatisticas();
        }

        private void CarregarProjetos()
        {
            listViewProjetos.Items.Clear();

            foreach (Projeto p in _service.ObterTodos())
            {
                ListViewItem item = new ListViewItem(p.Id.ToString());
                item.SubItems.Add(p.Nome);
                item.SubItems.Add(p.Responsavel ?? "—");
                item.SubItems.Add(p.DataInicio.ToShortDateString());
                item.SubItems.Add(p.DataFim.HasValue ? p.DataFim.Value.ToShortDateString() : "—");
                item.SubItems.Add(p.Status.ToString());
                item.SubItems.Add($"{p.PercentualConcluido}%");
                item.Tag = p;
                listViewProjetos.Items.Add(item);
            }
        }

        private void AtualizarEstatisticas()
        {
            lblTotal.Text = $"Total: {_service.TotalProjetos()}";
            lblEmAndamento.Text = $"Em andamento: {_service.ProjetosEmAndamento()}";
            lblConcluidos.Text = $"Concluídos: {_service.ProjetosConcluidos()}";
        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            using (FormProjeto form = new FormProjeto(null, _service))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    CarregarProjetos();
                    AtualizarEstatisticas();
                }
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            Projeto selecionado = ObterProjetoSelecionado();
            if (selecionado == null) return;

            using (FormProjeto form = new FormProjeto(selecionado, _service))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    CarregarProjetos();
                    AtualizarEstatisticas();
                }
            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            Projeto selecionado = ObterProjetoSelecionado();
            if (selecionado == null) return;

            DialogResult confirma = MessageBox.Show(
                $"Deseja excluir o projeto \"{selecionado.Nome}\"?",
                "Confirmar exclusão",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirma == DialogResult.Yes)
            {
                _service.Remover(selecionado.Id);
                CarregarProjetos();
                AtualizarEstatisticas();
            }
        }

        private void btnTarefas_Click(object sender, EventArgs e)
        {
            Projeto selecionado = ObterProjetoSelecionado();
            if (selecionado == null) return;

            using (FormTarefas form = new FormTarefas(selecionado, _service))
            {
                form.ShowDialog();
                CarregarProjetos();
                AtualizarEstatisticas();
            }
        }

        private Projeto ObterProjetoSelecionado()
        {
            if (listViewProjetos.SelectedItems.Count == 0)
            {
                MessageBox.Show("Selecione um projeto na lista.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return null;
            }
            return listViewProjetos.SelectedItems[0].Tag as Projeto;
        }

        private void listViewProjetos_DoubleClick(object sender, EventArgs e)
        {
            btnEditar_Click(sender, e);
        }
    }
}
