using System;
using System.Windows.Forms;
using AcademiaUnifev.Core.Models;
using AcademiaUnifev.Core.Services;

namespace AcademiaUnifev.UI.Forms
{
    public partial class FormProjeto : Form
    {
        private readonly ProjetoService _service;
        private readonly Projeto _projeto;
        private readonly bool _isEdicao;

        public FormProjeto(Projeto projeto, ProjetoService service)
        {
            InitializeComponent();
            _service = service;
            _isEdicao = projeto != null;
            _projeto = _isEdicao ? projeto : new Projeto();

            ConfigurarComboStatus();
            PreencherCampos();

            Text = _isEdicao ? "Editar Projeto" : "Novo Projeto";
        }

        private void ConfigurarComboStatus()
        {
            cboStatus.DataSource = Enum.GetValues(typeof(StatusProjeto));
        }

        private void PreencherCampos()
        {
            txtNome.Text = _projeto.Nome;
            txtDescricao.Text = _projeto.Descricao;
            txtResponsavel.Text = _projeto.Responsavel;
            dtpInicio.Value = _projeto.DataInicio == default ? DateTime.Today : _projeto.DataInicio;
            chkDataFim.Checked = _projeto.DataFim.HasValue;
            dtpFim.Enabled = _projeto.DataFim.HasValue;
            dtpFim.Value = _projeto.DataFim ?? DateTime.Today.AddMonths(1);
            cboStatus.SelectedItem = _projeto.Status;
        }

        private void chkDataFim_CheckedChanged(object sender, EventArgs e)
        {
            dtpFim.Enabled = chkDataFim.Checked;
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                MessageBox.Show("O nome do projeto é obrigatório.", "Validação",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNome.Focus();
                return;
            }

            if (chkDataFim.Checked && dtpFim.Value < dtpInicio.Value)
            {
                MessageBox.Show("A data de fim não pode ser anterior à data de início.", "Validação",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpFim.Focus();
                return;
            }

            _projeto.Nome = txtNome.Text.Trim();
            _projeto.Descricao = txtDescricao.Text.Trim();
            _projeto.Responsavel = txtResponsavel.Text.Trim();
            _projeto.DataInicio = dtpInicio.Value;
            _projeto.DataFim = chkDataFim.Checked ? (DateTime?)dtpFim.Value : null;
            _projeto.Status = (StatusProjeto)cboStatus.SelectedItem;

            try
            {
                if (_isEdicao)
                    _service.Atualizar(_projeto);
                else
                    _service.Adicionar(_projeto);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao salvar projeto: {ex.Message}", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
