namespace Ejemplo122
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.TxTnum1 = new System.Windows.Forms.TextBox();
            this.TxtNum2 = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.LBresultado = new System.Windows.Forms.Label();
            this.BtnCalcular = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Barcelona 24-25 Tipografstore", 27.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.label1.Location = new System.Drawing.Point(381, 33);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(92, 43);
            this.label1.TabIndex = 0;
            this.label1.Text = "Inicio";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("THE BOLD FONT (FREE VERSION)", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(173, 123);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(164, 19);
            this.label2.TabIndex = 1;
            this.label2.Text = "Ingrese un numero";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // TxTnum1
            // 
            this.TxTnum1.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.TxTnum1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxTnum1.ForeColor = System.Drawing.Color.Green;
            this.TxTnum1.Location = new System.Drawing.Point(361, 120);
            this.TxTnum1.MaxLength = 7;
            this.TxTnum1.Name = "TxTnum1";
            this.TxTnum1.Size = new System.Drawing.Size(112, 21);
            this.TxTnum1.TabIndex = 2;
            // 
            // TxtNum2
            // 
            this.TxtNum2.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.TxtNum2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtNum2.ForeColor = System.Drawing.Color.Green;
            this.TxtNum2.Location = new System.Drawing.Point(361, 179);
            this.TxtNum2.MaxLength = 7;
            this.TxtNum2.Name = "TxtNum2";
            this.TxtNum2.Size = new System.Drawing.Size(112, 21);
            this.TxtNum2.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("THE BOLD FONT (FREE VERSION)", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(173, 182);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(164, 19);
            this.label3.TabIndex = 3;
            this.label3.Text = "Ingrese un numero";
            // 
            // LBresultado
            // 
            this.LBresultado.AutoSize = true;
            this.LBresultado.Font = new System.Drawing.Font("THE BOLD FONT (FREE VERSION)", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBresultado.Location = new System.Drawing.Point(588, 148);
            this.LBresultado.Name = "LBresultado";
            this.LBresultado.Size = new System.Drawing.Size(0, 19);
            this.LBresultado.TabIndex = 5;
            // 
            // BtnCalcular
            // 
            this.BtnCalcular.BackColor = System.Drawing.Color.Lime;
            this.BtnCalcular.Font = new System.Drawing.Font("THE BOLD FONT (FREE VERSION)", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnCalcular.ForeColor = System.Drawing.Color.Black;
            this.BtnCalcular.Location = new System.Drawing.Point(361, 236);
            this.BtnCalcular.Name = "BtnCalcular";
            this.BtnCalcular.Size = new System.Drawing.Size(112, 31);
            this.BtnCalcular.TabIndex = 6;
            this.BtnCalcular.Text = "Calcular";
            this.BtnCalcular.UseVisualStyleBackColor = false;
            this.BtnCalcular.Click += new System.EventHandler(this.BtnCalcular_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.ClientSize = new System.Drawing.Size(933, 440);
            this.Controls.Add(this.BtnCalcular);
            this.Controls.Add(this.LBresultado);
            this.Controls.Add(this.TxtNum2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.TxTnum1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("THE BOLD FONT (FREE VERSION)", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "Form1";
            this.Text = "Ejemplo1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox TxTnum1;
        private System.Windows.Forms.TextBox TxtNum2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label LBresultado;
        private System.Windows.Forms.Button BtnCalcular;
    }
}

