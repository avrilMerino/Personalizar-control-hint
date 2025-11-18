namespace Personalizar_control_hint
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
            this.textBoxHint1 = new Personalizar_control_hint.TextBoxHint();
            this.SuspendLayout();
            // 
            // textBoxHint1
            // 
            this.textBoxHint1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxHint1.ForeColor = System.Drawing.Color.Gray;
            this.textBoxHint1.Hint = "Nombre";
            this.textBoxHint1.Location = new System.Drawing.Point(93, 64);
            this.textBoxHint1.Name = "textBoxHint1";
            this.textBoxHint1.Size = new System.Drawing.Size(206, 24);
            this.textBoxHint1.TabIndex = 1;
            this.textBoxHint1.Text = "Nombre";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(403, 386);
            this.Controls.Add(this.textBoxHint1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private TextBoxHint textBoxHint1;
    }
}

