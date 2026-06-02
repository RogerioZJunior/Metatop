namespace MetaTop
{
    partial class menuDoGerente
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.botaoCadastrarMeta = new System.Windows.Forms.Button();
            this.botaoConsultarMeta = new System.Windows.Forms.Button();
            this.botaoAtualizarMeta = new System.Windows.Forms.Button();
            this.logo = new System.Windows.Forms.Label();
            this.botaoExcluirMeta = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(300, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(217, 31);
            this.label1.TabIndex = 0;
            this.label1.Text = "Menu do Gerente";
            // 
            // botaoCadastrarMeta
            // 
            this.botaoCadastrarMeta.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.botaoCadastrarMeta.Location = new System.Drawing.Point(12, 104);
            this.botaoCadastrarMeta.Name = "botaoCadastrarMeta";
            this.botaoCadastrarMeta.Size = new System.Drawing.Size(200, 45);
            this.botaoCadastrarMeta.TabIndex = 1;
            this.botaoCadastrarMeta.Text = "Cadastra meta";
            this.botaoCadastrarMeta.UseVisualStyleBackColor = true;
            this.botaoCadastrarMeta.Click += new System.EventHandler(this.botaoCadastrarMeta_Click);
            // 
            // botaoConsultarMeta
            // 
            this.botaoConsultarMeta.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold);
            this.botaoConsultarMeta.Location = new System.Drawing.Point(12, 155);
            this.botaoConsultarMeta.Name = "botaoConsultarMeta";
            this.botaoConsultarMeta.Size = new System.Drawing.Size(200, 45);
            this.botaoConsultarMeta.TabIndex = 2;
            this.botaoConsultarMeta.Text = "Consultar meta";
            this.botaoConsultarMeta.UseVisualStyleBackColor = true;
            this.botaoConsultarMeta.Click += new System.EventHandler(this.botaoConsultarMeta_Click);
            // 
            // botaoAtualizarMeta
            // 
            this.botaoAtualizarMeta.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold);
            this.botaoAtualizarMeta.Location = new System.Drawing.Point(12, 206);
            this.botaoAtualizarMeta.Name = "botaoAtualizarMeta";
            this.botaoAtualizarMeta.Size = new System.Drawing.Size(200, 45);
            this.botaoAtualizarMeta.TabIndex = 3;
            this.botaoAtualizarMeta.Text = "Atualizar meta";
            this.botaoAtualizarMeta.UseVisualStyleBackColor = true;
            this.botaoAtualizarMeta.Click += new System.EventHandler(this.botaoAtualizarMeta_Click);
            // 
            // logo
            // 
            this.logo.AutoSize = true;
            this.logo.Location = new System.Drawing.Point(480, 199);
            this.logo.Name = "logo";
            this.logo.Size = new System.Drawing.Size(95, 13);
            this.logo.TabIndex = 5;
            this.logo.Text = "LOGO placeholder";
            // 
            // botaoExcluirMeta
            // 
            this.botaoExcluirMeta.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold);
            this.botaoExcluirMeta.Location = new System.Drawing.Point(12, 257);
            this.botaoExcluirMeta.Name = "botaoExcluirMeta";
            this.botaoExcluirMeta.Size = new System.Drawing.Size(200, 45);
            this.botaoExcluirMeta.TabIndex = 6;
            this.botaoExcluirMeta.Text = "Excluir meta";
            this.botaoExcluirMeta.UseVisualStyleBackColor = true;
            this.botaoExcluirMeta.Click += new System.EventHandler(this.botaoExcluirMeta_Click);
            // 
            // menuDoGerente
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(804, 450);
            this.Controls.Add(this.botaoExcluirMeta);
            this.Controls.Add(this.logo);
            this.Controls.Add(this.botaoAtualizarMeta);
            this.Controls.Add(this.botaoConsultarMeta);
            this.Controls.Add(this.botaoCadastrarMeta);
            this.Controls.Add(this.label1);
            this.Enabled = false;
            this.Name = "menuDoGerente";
            this.Text = "Menu do Gerente";
            this.Load += new System.EventHandler(this.menuDoGerente_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button botaoCadastrarMeta;
        private System.Windows.Forms.Button botaoConsultarMeta;
        private System.Windows.Forms.Button botaoAtualizarMeta;
        private System.Windows.Forms.Label logo;
        private System.Windows.Forms.Button botaoExcluirMeta;
    }
}

