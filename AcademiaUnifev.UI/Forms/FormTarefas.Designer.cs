namespace AcademiaUnifev.UI.Forms
{
    partial class FormTarefas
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
            this.lblProgresso = new System.Windows.Forms.Label();
            this.lblProjeto = new System.Windows.Forms.Label();
            this.listViewTarefas = new System.Windows.Forms.ListView();
            this.colTarefaId = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colTitulo = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colDescricaoTarefa = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colResponsavelTarefa = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colCriacao = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colStatusTarefa = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.panelBotoes = new System.Windows.Forms.Panel();
            this.btnFechar = new System.Windows.Forms.Button();
            this.btnExcluirTarefa = new System.Windows.Forms.Button();
            this.btnConcluirTarefa = new System.Windows.Forms.Button();
            this.btnNovaTarefa = new System.Windows.Forms.Button();
            this.panelTopo.SuspendLayout();
            this.panelBotoes.SuspendLayout();
            this.SuspendLayout();
            //
            // panelTopo
            //
            this.panelTopo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(124)))), ((int)(((byte)(16)))));
            this.panelTopo.Controls.Add(this.lblProgresso);
            this.panelTopo.Controls.Add(this.lblProjeto);
            this.panelTopo.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTopo.Location = new System.Drawing.Point(0, 0);
            this.panelTopo.Name = "panelTopo";
            this.panelTopo.Size = new System.Drawing.Size(784, 65);
            this.panelTopo.TabIndex = 0;
            //
            // lblProjeto
            //
            this.lblProjeto.AutoSize = true;
            this.lblProjeto.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblProjeto.ForeColor = System.Drawing.Color.White;
            this.lblProjeto.Location = new System.Drawing.Point(10, 8);
            this.lblProjeto.Name = "lblProjeto";
            this.lblProjeto.Size = new System.Drawing.Size(80, 25);
            this.lblProjeto.TabIndex = 0;
            this.lblProjeto.Text = "Projeto: —";
            //
            // lblProgresso
            //
            this.lblProgresso.AutoSize = true;
            this.lblProgresso.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblProgresso.ForeColor = System.Drawing.Color.White;
            this.lblProgresso.Location = new System.Drawing.Point(13, 40);
            this.lblProgresso.Name = "lblProgresso";
            this.lblProgresso.Size = new System.Drawing.Size(80, 15);
            this.lblProgresso.TabIndex = 1;
            this.lblProgresso.Text = "Progresso: —";
            //
            // listViewTarefas
            //
            this.listViewTarefas.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colTarefaId,
            this.colTitulo,
            this.colDescricaoTarefa,
            this.colResponsavelTarefa,
            this.colCriacao,
            this.colStatusTarefa});
            this.listViewTarefas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listViewTarefas.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.listViewTarefas.FullRowSelect = true;
            this.listViewTarefas.GridLines = true;
            this.listViewTarefas.Location = new System.Drawing.Point(0, 65);
            this.listViewTarefas.MultiSelect = false;
            this.listViewTarefas.Name = "listViewTarefas";
            this.listViewTarefas.Size = new System.Drawing.Size(784, 346);
            this.listViewTarefas.TabIndex = 1;
            this.listViewTarefas.UseCompatibleStateImageBehavior = false;
            this.listViewTarefas.View = System.Windows.Forms.View.Details;
            //
            // colTarefaId
            //
            this.colTarefaId.Text = "ID";
            this.colTarefaId.Width = 40;
            //
            // colTitulo
            //
            this.colTitulo.Text = "Título";
            this.colTitulo.Width = 200;
            //
            // colDescricaoTarefa
            //
            this.colDescricaoTarefa.Text = "Descrição";
            this.colDescricaoTarefa.Width = 180;
            //
            // colResponsavelTarefa
            //
            this.colResponsavelTarefa.Text = "Responsável";
            this.colResponsavelTarefa.Width = 130;
            //
            // colCriacao
            //
            this.colCriacao.Text = "Criação";
            this.colCriacao.Width = 90;
            //
            // colStatusTarefa
            //
            this.colStatusTarefa.Text = "Status";
            this.colStatusTarefa.Width = 90;
            //
            // panelBotoes
            //
            this.panelBotoes.Controls.Add(this.btnFechar);
            this.panelBotoes.Controls.Add(this.btnExcluirTarefa);
            this.panelBotoes.Controls.Add(this.btnConcluirTarefa);
            this.panelBotoes.Controls.Add(this.btnNovaTarefa);
            this.panelBotoes.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBotoes.Location = new System.Drawing.Point(0, 411);
            this.panelBotoes.Name = "panelBotoes";
            this.panelBotoes.Size = new System.Drawing.Size(784, 50);
            this.panelBotoes.TabIndex = 2;
            //
            // btnNovaTarefa
            //
            this.btnNovaTarefa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(124)))), ((int)(((byte)(16)))));
            this.btnNovaTarefa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNovaTarefa.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnNovaTarefa.ForeColor = System.Drawing.Color.White;
            this.btnNovaTarefa.Location = new System.Drawing.Point(12, 10);
            this.btnNovaTarefa.Name = "btnNovaTarefa";
            this.btnNovaTarefa.Size = new System.Drawing.Size(130, 30);
            this.btnNovaTarefa.TabIndex = 0;
            this.btnNovaTarefa.Text = "+ Nova Tarefa";
            this.btnNovaTarefa.UseVisualStyleBackColor = false;
            this.btnNovaTarefa.Click += new System.EventHandler(this.btnNovaTarefa_Click);
            //
            // btnConcluirTarefa
            //
            this.btnConcluirTarefa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
            this.btnConcluirTarefa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConcluirTarefa.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnConcluirTarefa.ForeColor = System.Drawing.Color.White;
            this.btnConcluirTarefa.Location = new System.Drawing.Point(152, 10);
            this.btnConcluirTarefa.Name = "btnConcluirTarefa";
            this.btnConcluirTarefa.Size = new System.Drawing.Size(130, 30);
            this.btnConcluirTarefa.TabIndex = 1;
            this.btnConcluirTarefa.Text = "Concluir Tarefa";
            this.btnConcluirTarefa.UseVisualStyleBackColor = false;
            this.btnConcluirTarefa.Click += new System.EventHandler(this.btnConcluirTarefa_Click);
            //
            // btnExcluirTarefa
            //
            this.btnExcluirTarefa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(43)))), ((int)(((byte)(28)))));
            this.btnExcluirTarefa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExcluirTarefa.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnExcluirTarefa.ForeColor = System.Drawing.Color.White;
            this.btnExcluirTarefa.Location = new System.Drawing.Point(292, 10);
            this.btnExcluirTarefa.Name = "btnExcluirTarefa";
            this.btnExcluirTarefa.Size = new System.Drawing.Size(130, 30);
            this.btnExcluirTarefa.TabIndex = 2;
            this.btnExcluirTarefa.Text = "Excluir Tarefa";
            this.btnExcluirTarefa.UseVisualStyleBackColor = false;
            this.btnExcluirTarefa.Click += new System.EventHandler(this.btnExcluirTarefa_Click);
            //
            // btnFechar
            //
            this.btnFechar.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnFechar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFechar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnFechar.Location = new System.Drawing.Point(672, 10);
            this.btnFechar.Name = "btnFechar";
            this.btnFechar.Size = new System.Drawing.Size(100, 30);
            this.btnFechar.TabIndex = 3;
            this.btnFechar.Text = "Fechar";
            this.btnFechar.UseVisualStyleBackColor = true;
            this.btnFechar.Click += new System.EventHandler(this.btnFechar_Click);
            //
            // FormTarefas
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 461);
            this.Controls.Add(this.listViewTarefas);
            this.Controls.Add(this.panelBotoes);
            this.Controls.Add(this.panelTopo);
            this.MinimumSize = new System.Drawing.Size(600, 450);
            this.Name = "FormTarefas";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Gerenciar Tarefas";
            this.panelTopo.ResumeLayout(false);
            this.panelTopo.PerformLayout();
            this.panelBotoes.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelTopo;
        private System.Windows.Forms.Label lblProjeto;
        private System.Windows.Forms.Label lblProgresso;
        private System.Windows.Forms.ListView listViewTarefas;
        private System.Windows.Forms.ColumnHeader colTarefaId;
        private System.Windows.Forms.ColumnHeader colTitulo;
        private System.Windows.Forms.ColumnHeader colDescricaoTarefa;
        private System.Windows.Forms.ColumnHeader colResponsavelTarefa;
        private System.Windows.Forms.ColumnHeader colCriacao;
        private System.Windows.Forms.ColumnHeader colStatusTarefa;
        private System.Windows.Forms.Panel panelBotoes;
        private System.Windows.Forms.Button btnNovaTarefa;
        private System.Windows.Forms.Button btnConcluirTarefa;
        private System.Windows.Forms.Button btnExcluirTarefa;
        private System.Windows.Forms.Button btnFechar;
    }
}
