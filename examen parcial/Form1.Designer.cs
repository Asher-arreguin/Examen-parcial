namespace examen_parcial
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
            this.numero1 = new System.Windows.Forms.TextBox();
            this.numero2 = new System.Windows.Forms.TextBox();
            this.promedio = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.materia1 = new System.Windows.Forms.Label();
            this.Materia2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // numero1
            // 
            this.numero1.Location = new System.Drawing.Point(94, 124);
            this.numero1.Name = "numero1";
            this.numero1.Size = new System.Drawing.Size(100, 20);
            this.numero1.TabIndex = 0;
            this.numero1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // numero2
            // 
            this.numero2.Location = new System.Drawing.Point(94, 88);
            this.numero2.Name = "numero2";
            this.numero2.Size = new System.Drawing.Size(100, 20);
            this.numero2.TabIndex = 1;
            this.numero2.TextChanged += new System.EventHandler(this.numero2_TextChanged);
            // 
            // promedio
            // 
            this.promedio.AutoSize = true;
            this.promedio.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.promedio.Location = new System.Drawing.Point(61, 33);
            this.promedio.Name = "promedio";
            this.promedio.Size = new System.Drawing.Size(133, 25);
            this.promedio.TabIndex = 2;
            this.promedio.Text = "PROMEDIO";
            this.promedio.Click += new System.EventHandler(this.label1_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(104, 190);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 3;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // materia1
            // 
            this.materia1.AutoSize = true;
            this.materia1.Location = new System.Drawing.Point(12, 88);
            this.materia1.Name = "materia1";
            this.materia1.Size = new System.Drawing.Size(61, 13);
            this.materia1.TabIndex = 4;
            this.materia1.Text = "MATERIA1";
            this.materia1.Click += new System.EventHandler(this.materia1_Click);
            // 
            // Materia2
            // 
            this.Materia2.AutoSize = true;
            this.Materia2.Location = new System.Drawing.Point(15, 127);
            this.Materia2.Name = "Materia2";
            this.Materia2.Size = new System.Drawing.Size(61, 13);
            this.Materia2.TabIndex = 5;
            this.Materia2.Text = "MATERIA2";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Materia2);
            this.Controls.Add(this.materia1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.promedio);
            this.Controls.Add(this.numero2);
            this.Controls.Add(this.numero1);
            this.Name = "Form1";
            this.Text = " ";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox numero1;
        private System.Windows.Forms.TextBox numero2;
        private System.Windows.Forms.Label promedio;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label materia1;
        private System.Windows.Forms.Label Materia2;
    }
}

