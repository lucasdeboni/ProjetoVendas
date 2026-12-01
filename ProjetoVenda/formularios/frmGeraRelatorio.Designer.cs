namespace ProjetoVenda.formularios
{
    partial class frmGeraRelatorio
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
            label2 = new Label();
            label1 = new Label();
            numAno = new NumericUpDown();
            numMes = new NumericUpDown();
            btnGerarRelatorio = new Button();
            ((System.ComponentModel.ISupportInitialize)numAno).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numMes).BeginInit();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(108, 36);
            label2.Name = "label2";
            label2.Size = new Size(29, 15);
            label2.TabIndex = 7;
            label2.Text = "Ano";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(32, 36);
            label1.Name = "label1";
            label1.Size = new Size(29, 15);
            label1.TabIndex = 8;
            label1.Text = "Mês";
            // 
            // numAno
            // 
            numAno.Location = new Point(108, 54);
            numAno.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numAno.Name = "numAno";
            numAno.Size = new Size(101, 23);
            numAno.TabIndex = 6;
            // 
            // numMes
            // 
            numMes.Location = new Point(32, 54);
            numMes.Maximum = new decimal(new int[] { 12, 0, 0, 0 });
            numMes.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numMes.Name = "numMes";
            numMes.Size = new Size(70, 23);
            numMes.TabIndex = 5;
            numMes.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnGerarRelatorio
            // 
            btnGerarRelatorio.Location = new Point(66, 111);
            btnGerarRelatorio.Name = "btnGerarRelatorio";
            btnGerarRelatorio.Size = new Size(99, 54);
            btnGerarRelatorio.TabIndex = 4;
            btnGerarRelatorio.Text = "Gerar Relatório";
            btnGerarRelatorio.UseVisualStyleBackColor = true;
            btnGerarRelatorio.Click += btnGerarRelatorio_Click;
            btnGerarRelatorio.KeyPress += btnGerarRelatorio_KeyPress;
            // 
            // frmGeraRelatorio
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(243, 177);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(numAno);
            Controls.Add(numMes);
            Controls.Add(btnGerarRelatorio);
            Name = "frmGeraRelatorio";
            Text = "Gera Relatorio";
            Load += frmGeraRelatorio_Load;
            ((System.ComponentModel.ISupportInitialize)numAno).EndInit();
            ((System.ComponentModel.ISupportInitialize)numMes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label2;
        private Label label1;
        private NumericUpDown numAno;
        private NumericUpDown numMes;
        private Button btnGerarRelatorio;
    }
}