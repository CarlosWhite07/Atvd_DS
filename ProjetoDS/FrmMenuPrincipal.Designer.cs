namespace ProjetoDS
{
    partial class FrmMenuPrincipal
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMenuPrincipal));
            this.btncliente = new System.Windows.Forms.Button();
            this.btnnota = new System.Windows.Forms.Button();
            this.btnsair = new System.Windows.Forms.Button();
            this.btnfornecedor = new System.Windows.Forms.Button();
            this.btnproduto = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btncliente
            // 
            this.btncliente.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.btncliente.Location = new System.Drawing.Point(421, 41);
            this.btncliente.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.btncliente.Name = "btncliente";
            this.btncliente.Size = new System.Drawing.Size(198, 55);
            this.btncliente.TabIndex = 0;
            this.btncliente.Text = "Cliente";
            this.btncliente.UseVisualStyleBackColor = false;
            // 
            // btnnota
            // 
            this.btnnota.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.btnnota.Location = new System.Drawing.Point(421, 318);
            this.btnnota.Margin = new System.Windows.Forms.Padding(5);
            this.btnnota.Name = "btnnota";
            this.btnnota.Size = new System.Drawing.Size(198, 55);
            this.btnnota.TabIndex = 1;
            this.btnnota.Text = "Nota Fiscal";
            this.btnnota.UseVisualStyleBackColor = false;
            // 
            // btnsair
            // 
            this.btnsair.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.btnsair.Location = new System.Drawing.Point(421, 467);
            this.btnsair.Margin = new System.Windows.Forms.Padding(5);
            this.btnsair.Name = "btnsair";
            this.btnsair.Size = new System.Drawing.Size(198, 55);
            this.btnsair.TabIndex = 2;
            this.btnsair.Text = "Sair";
            this.btnsair.UseVisualStyleBackColor = false;
            // 
            // btnfornecedor
            // 
            this.btnfornecedor.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.btnfornecedor.Location = new System.Drawing.Point(421, 221);
            this.btnfornecedor.Margin = new System.Windows.Forms.Padding(5);
            this.btnfornecedor.Name = "btnfornecedor";
            this.btnfornecedor.Size = new System.Drawing.Size(198, 55);
            this.btnfornecedor.TabIndex = 3;
            this.btnfornecedor.Text = "Fornecedor";
            this.btnfornecedor.UseVisualStyleBackColor = false;
            // 
            // btnproduto
            // 
            this.btnproduto.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.btnproduto.Location = new System.Drawing.Point(421, 126);
            this.btnproduto.Margin = new System.Windows.Forms.Padding(5);
            this.btnproduto.Name = "btnproduto";
            this.btnproduto.Size = new System.Drawing.Size(198, 55);
            this.btnproduto.TabIndex = 4;
            this.btnproduto.Text = "Produto";
            this.btnproduto.UseVisualStyleBackColor = false;
            // 
            // FrmMenuPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1102, 563);
            this.Controls.Add(this.btnproduto);
            this.Controls.Add(this.btnfornecedor);
            this.Controls.Add(this.btnsair);
            this.Controls.Add(this.btnnota);
            this.Controls.Add(this.btncliente);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmMenuPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FrmMenuPrincipal";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btncliente;
        private System.Windows.Forms.Button btnnota;
        private System.Windows.Forms.Button btnsair;
        private System.Windows.Forms.Button btnfornecedor;
        private System.Windows.Forms.Button btnproduto;
    }
}