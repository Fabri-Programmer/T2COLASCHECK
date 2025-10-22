namespace T2COLAS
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
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.Bencolar = new System.Windows.Forms.Button();
            this.Bdesencolar = new System.Windows.Forms.Button();
            this.Bmostrar = new System.Windows.Forms.Button();
            this.Bmodificar = new System.Windows.Forms.Button();
            this.Blimpiar = new System.Windows.Forms.Button();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(209, 37);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(93, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "COLAS";
            // 
            // listBox1
            // 
            this.listBox1.FormattingEnabled = true;
            this.listBox1.ItemHeight = 16;
            this.listBox1.Location = new System.Drawing.Point(184, 114);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(160, 212);
            this.listBox1.TabIndex = 1;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(401, 93);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(128, 22);
            this.textBox1.TabIndex = 2;
            // 
            // Bencolar
            // 
            this.Bencolar.Location = new System.Drawing.Point(560, 80);
            this.Bencolar.Name = "Bencolar";
            this.Bencolar.Size = new System.Drawing.Size(117, 35);
            this.Bencolar.TabIndex = 6;
            this.Bencolar.Text = "Encolar";
            this.Bencolar.UseVisualStyleBackColor = true;
            this.Bencolar.Click += new System.EventHandler(this.Bencolar_Click);
            // 
            // Bdesencolar
            // 
            this.Bdesencolar.Location = new System.Drawing.Point(560, 133);
            this.Bdesencolar.Name = "Bdesencolar";
            this.Bdesencolar.Size = new System.Drawing.Size(117, 35);
            this.Bdesencolar.TabIndex = 7;
            this.Bdesencolar.Text = "Desencolar";
            this.Bdesencolar.UseVisualStyleBackColor = true;
            this.Bdesencolar.Click += new System.EventHandler(this.Bdesencolar_Click);
            // 
            // Bmostrar
            // 
            this.Bmostrar.Location = new System.Drawing.Point(560, 199);
            this.Bmostrar.Name = "Bmostrar";
            this.Bmostrar.Size = new System.Drawing.Size(117, 34);
            this.Bmostrar.TabIndex = 8;
            this.Bmostrar.Text = "Mostrar";
            this.Bmostrar.UseVisualStyleBackColor = true;
            this.Bmostrar.Click += new System.EventHandler(this.Bmostrar_Click);
            // 
            // Bmodificar
            // 
            this.Bmodificar.Location = new System.Drawing.Point(560, 264);
            this.Bmodificar.Name = "Bmodificar";
            this.Bmodificar.Size = new System.Drawing.Size(117, 30);
            this.Bmodificar.TabIndex = 9;
            this.Bmodificar.Text = "Modificar";
            this.Bmodificar.UseVisualStyleBackColor = true;
            this.Bmodificar.Click += new System.EventHandler(this.Bmodificar_Click);
            // 
            // Blimpiar
            // 
            this.Blimpiar.Location = new System.Drawing.Point(560, 325);
            this.Blimpiar.Name = "Blimpiar";
            this.Blimpiar.Size = new System.Drawing.Size(117, 30);
            this.Blimpiar.TabIndex = 10;
            this.Blimpiar.Text = "Limpiar";
            this.Blimpiar.UseVisualStyleBackColor = true;
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(410, 268);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(128, 22);
            this.textBox2.TabIndex = 11;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.Blimpiar);
            this.Controls.Add(this.Bmodificar);
            this.Controls.Add(this.Bmostrar);
            this.Controls.Add(this.Bdesencolar);
            this.Controls.Add(this.Bencolar);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button Bencolar;
        private System.Windows.Forms.Button Bdesencolar;
        private System.Windows.Forms.Button Bmostrar;
        private System.Windows.Forms.Button Bmodificar;
        private System.Windows.Forms.Button Blimpiar;
        private System.Windows.Forms.TextBox textBox2;
    }
}

