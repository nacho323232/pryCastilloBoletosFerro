namespace pryCastilloBoletosFerro
{
    partial class frmBoletos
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
            lblDistancia = new Label();
            lblCantidadDias = new Label();
            txtDistancia = new TextBox();
            nudCantidadDias = new NumericUpDown();
            btnCalcular = new Button();
            lstResultado = new ListBox();
            ((System.ComponentModel.ISupportInitialize)nudCantidadDias).BeginInit();
            SuspendLayout();
            // 
            // lblDistancia
            // 
            lblDistancia.AutoSize = true;
            lblDistancia.Font = new Font("Segoe UI", 11F);
            lblDistancia.Location = new Point(65, 52);
            lblDistancia.Name = "lblDistancia";
            lblDistancia.Size = new Size(70, 20);
            lblDistancia.TabIndex = 0;
            lblDistancia.Text = "Distancia";
            // 
            // lblCantidadDias
            // 
            lblCantidadDias.AutoSize = true;
            lblCantidadDias.Font = new Font("Segoe UI", 11F);
            lblCantidadDias.Location = new Point(60, 116);
            lblCantidadDias.Name = "lblCantidadDias";
            lblCantidadDias.Size = new Size(123, 20);
            lblCantidadDias.TabIndex = 1;
            lblCantidadDias.Text = "Cantidad de Dias";
            // 
            // txtDistancia
            // 
            txtDistancia.Font = new Font("Segoe UI", 11F);
            txtDistancia.Location = new Point(200, 52);
            txtDistancia.Name = "txtDistancia";
            txtDistancia.Size = new Size(129, 27);
            txtDistancia.TabIndex = 2;
            txtDistancia.KeyPress += txtDistancia_KeyPress;
            // 
            // nudCantidadDias
            // 
            nudCantidadDias.Font = new Font("Segoe UI", 11F);
            nudCantidadDias.Location = new Point(200, 114);
            nudCantidadDias.Name = "nudCantidadDias";
            nudCantidadDias.Size = new Size(129, 27);
            nudCantidadDias.TabIndex = 3;
            // 
            // btnCalcular
            // 
            btnCalcular.Font = new Font("Segoe UI", 11F);
            btnCalcular.Location = new Point(254, 276);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(75, 29);
            btnCalcular.TabIndex = 4;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = true;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // lstResultado
            // 
            lstResultado.Font = new Font("Segoe UI", 11F);
            lstResultado.FormattingEnabled = true;
            lstResultado.ItemHeight = 20;
            lstResultado.Location = new Point(65, 166);
            lstResultado.Name = "lstResultado";
            lstResultado.Size = new Size(264, 84);
            lstResultado.TabIndex = 5;
            // 
            // Boletos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(417, 365);
            Controls.Add(lstResultado);
            Controls.Add(btnCalcular);
            Controls.Add(nudCantidadDias);
            Controls.Add(txtDistancia);
            Controls.Add(lblCantidadDias);
            Controls.Add(lblDistancia);
            Name = "Boletos";
            Text = "Boletos";
            ((System.ComponentModel.ISupportInitialize)nudCantidadDias).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblDistancia;
        private Label lblCantidadDias;
        private TextBox txtDistancia;
        private NumericUpDown nudCantidadDias;
        private Button btnCalcular;
        private ListBox lstResultado;
    }
}