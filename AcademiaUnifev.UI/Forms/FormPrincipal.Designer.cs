namespace AcademiaUnifev.UI.Forms
{
    partial class FormPrincipal
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelTopo = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.panelEstatisticas = new System.Windows.Forms.Panel();
            this.lblConcluidos = new System.Windows.Forms.Label();
            this.lblEmAndamento = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.panelBotoes = new System.Windows.Forms.Panel();
            this.btnTarefas = new System.Windows.Forms.Button();
            this.btnExcluir = new System.Windows.Forms.Button();
            this.btnEditar = new System.Windows.Forms.Button();
            this.btnNovo = new System.Windows.Forms.Button();
            this.listViewProjetos = new System.Windows.Forms.ListView();
            this.colId = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colNome = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colResponsavel = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colInicio = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colFim = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colStatus = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colProgresso = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.panelTopo.SuspendLayout();
            this.panelEstatisticas.SuspendLayout();
            this.panelBotoes.SuspendLayout();
            this.SuspendLayout();
            //
            // panelTopo
            //
            this.panelTopo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
            this.panelTopo.Controls.Add(this.lblTitulo);
            this.panelTopo.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTopo.Location = new System.Drawing.Point(0, 0);
            this.panelTopo.Name = "panelTopo";
            this.panelTopo.Size = new System.Drawing.Size(884, 60);
            this.panelTopo.TabIndex = 0;
            //
            // lblTitulo
            //
            this.lblTitulo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(0, 0);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(884, 60);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Gerenciador de Projetos — Academia Unifev";
            this.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // panelEstatisticas
            //
            this.panelEstatisticas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.panelEstatisticas.Controls.Add(this.lblConcluidos);
            this.panelEstatisticas.Controls.Add(this.lblEmAndamento);
            this.panelEstatisticas.Controls.Add(this.lblTotal);
            this.panelEstatisticas.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelEstatisticas.Location = new System.Drawing.Point(0, 60);
            this.panelEstatisticas.Name = "panelEstatisticas";
            this.panelEstatisticas.Size = new System.Drawing.Size(884, 36);
            this.panelEstatisticas.TabIndex = 1;
            //
            // lblTotal
            //
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTotal.Location = new System.Drawing.Point(12, 10);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(50, 15);
            this.lblTotal.TabIndex = 0;
            this.lblTotal.Text = "Total: 0";
            //
            // lblEmAndamento
            //
            this.lblEmAndamento.AutoSize = true;
            this.lblEmAndamento.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEmAndamento.ForeColor = System.Drawing.Color.DarkOrange;
            this.lblEmAndamento.Location = new System.Drawing.Point(120, 10);
            this.lblEmAndamento.Name = "lblEmAndamento";
            this.lblEmAndamento.Size = new System.Drawing.Size(100, 15);
            this.lblEmAndamento.TabIndex = 1;
            this.lblEmAndamento.Text = "Em andamento: 0";
            //
            // lblConcluidos
            //
            this.lblConcluidos.AutoSize = true;
            this.lblConcluidos.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblConcluidos.ForeColor = System.Drawing.Color.Green;
            this.lblConcluidos.Location = new System.Drawing.Point(270, 10);
            this.lblConcluidos.Name = "lblConcluidos";
            this.lblConcluidos.Size = new System.Drawing.Size(80, 15);
            this.lblConcluidos.TabIndex = 2;
            this.lblConcluidos.Text = "Concluídos: 0";
            //
            // panelBotoes
            //
            this.panelBotoes.Controls.Add(this.btnTarefas);
            this.panelBotoes.Controls.Add(this.btnExcluir);
            this.panelBotoes.Controls.Add(this.btnEditar);
            this.panelBotoes.Controls.Add(this.btnNovo);
            this.panelBotoes.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBotoes.Location = new System.Drawing.Point(0, 461);
            this.panelBotoes.Name = "panelBotoes";
            this.panelBotoes.Size = new System.Drawing.Size(884, 50);
            this.panelBotoes.TabIndex = 2;
            //
            // btnNovo
            //
            this.btnNovo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
            this.btnNovo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNovo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnNovo.ForeColor = System.Drawing.Color.White;
            this.btnNovo.Location = new System.Drawing.Point(12, 10);
            this.btnNovo.Name = "btnNovo";
            this.btnNovo.Size = new System.Drawing.Size(140, 30);
            this.btnNovo.TabIndex = 0;
            this.btnNovo.Text = "+ Novo Projeto";
            this.btnNovo.UseVisualStyleBackColor = false;
            this.btnNovo.Click += new System.EventHandler(this.btnNovo_Click);
            //
            // btnEditar
            //
            this.btnEditar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnEditar.Location = new System.Drawing.Point(162, 10);
            this.btnEditar.Name = "btnEditar";
            this.btnEditar.Size = new System.Drawing.Size(140, 30);
            this.btnEditar.TabIndex = 1;
            this.btnEditar.Text = "Editar Projeto";
            this.btnEditar.UseVisualStyleBackColor = true;
            this.btnEditar.Click += new System.EventHandler(this.btnEditar_Click);
            //
            // btnExcluir
            //
            this.btnExcluir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(43)))), ((int)(((byte)(28)))));
            this.btnExcluir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExcluir.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnExcluir.ForeColor = System.Drawing.Color.White;
            this.btnExcluir.Location = new System.Drawing.Point(312, 10);
            this.btnExcluir.Name = "btnExcluir";
            this.btnExcluir.Size = new System.Drawing.Size(140, 30);
            this.btnExcluir.TabIndex = 2;
            this.btnExcluir.Text = "Excluir Projeto";
            this.btnExcluir.UseVisualStyleBackColor = false;
            this.btnExcluir.Click += new System.EventHandler(this.btnExcluir_Click);
            //
            // btnTarefas
            //
            this.btnTarefas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(124)))), ((int)(((byte)(16)))));
            this.btnTarefas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTarefas.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnTarefas.ForeColor = System.Drawing.Color.White;
            this.btnTarefas.Location = new System.Drawing.Point(462, 10);
            this.btnTarefas.Name = "btnTarefas";
            this.btnTarefas.Size = new System.Drawing.Size(160, 30);
            this.btnTarefas.TabIndex = 3;
            this.btnTarefas.Text = "Gerenciar Tarefas";
            this.btnTarefas.UseVisualStyleBackColor = false;
            this.btnTarefas.Click += new System.EventHandler(this.btnTarefas_Click);
            //
            // listViewProjetos
            //
            this.listViewProjetos.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colId,
            this.colNome,
            this.colResponsavel,
            this.colInicio,
            this.colFim,
            this.colStatus,
            this.colProgresso});
            this.listViewProjetos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listViewProjetos.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.listViewProjetos.FullRowSelect = true;
            this.listViewProjetos.GridLines = true;
            this.listViewProjetos.Location = new System.Drawing.Point(0, 96);
            this.listViewProjetos.MultiSelect = false;
            this.listViewProjetos.Name = "listViewProjetos";
            this.listViewProjetos.Size = new System.Drawing.Size(884, 365);
            this.listViewProjetos.TabIndex = 3;
            this.listViewProjetos.UseCompatibleStateImageBehavior = false;
            this.listViewProjetos.View = System.Windows.Forms.View.Details;
            this.listViewProjetos.DoubleClick += new System.EventHandler(this.listViewProjetos_DoubleClick);
            //
            // colId
            //
            this.colId.Text = "ID";
            this.colId.Width = 40;
            //
            // colNome
            //
            this.colNome.Text = "Nome do Projeto";
            this.colNome.Width = 200;
            //
            // colResponsavel
            //
            this.colResponsavel.Text = "Responsável";
            this.colResponsavel.Width = 130;
            //
            // colInicio
            //
            this.colInicio.Text = "Data Início";
            this.colInicio.Width = 90;
            //
            // colFim
            //
            this.colFim.Text = "Data Fim";
            this.colFim.Width = 90;
            //
            // colStatus
            //
            this.colStatus.Text = "Status";
            this.colStatus.Width = 110;
            //
            // colProgresso
            //
            this.colProgresso.Text = "Progresso";
            this.colProgresso.Width = 80;
            //
            // FormPrincipal
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 511);
            this.Controls.Add(this.listViewProjetos);
            this.Controls.Add(this.panelBotoes);
            this.Controls.Add(this.panelEstatisticas);
            this.Controls.Add(this.panelTopo);
            this.MinimumSize = new System.Drawing.Size(700, 500);
            this.Name = "FormPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gerenciador de Projetos — Academia Unifev";
            this.panelTopo.ResumeLayout(false);
            this.panelEstatisticas.ResumeLayout(false);
            this.panelEstatisticas.PerformLayout();
            this.panelBotoes.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelTopo;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Panel panelEstatisticas;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblEmAndamento;
        private System.Windows.Forms.Label lblConcluidos;
        private System.Windows.Forms.Panel panelBotoes;
        private System.Windows.Forms.Button btnNovo;
        private System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.Button btnExcluir;
        private System.Windows.Forms.Button btnTarefas;
        private System.Windows.Forms.ListView listViewProjetos;
        private System.Windows.Forms.ColumnHeader colId;
        private System.Windows.Forms.ColumnHeader colNome;
        private System.Windows.Forms.ColumnHeader colResponsavel;
        private System.Windows.Forms.ColumnHeader colInicio;
        private System.Windows.Forms.ColumnHeader colFim;
        private System.Windows.Forms.ColumnHeader colStatus;
        private System.Windows.Forms.ColumnHeader colProgresso;
    }
}
