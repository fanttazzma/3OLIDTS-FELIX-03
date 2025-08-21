namespace _3OLIDTS_FELIX_03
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.TEMPERATURA = new System.Windows.Forms.Label();
            this.lbCelsius = new System.Windows.Forms.Label();
            this.lbFarenheit = new System.Windows.Forms.Label();
            this.lbKelvin = new System.Windows.Forms.Label();
            this.tbCelsius = new System.Windows.Forms.TextBox();
            this.tbFarenheit = new System.Windows.Forms.TextBox();
            this.tbKelvin = new System.Windows.Forms.TextBox();
            this.btCalcular = new System.Windows.Forms.Button();
            this.btLimpiar = new System.Windows.Forms.Button();
            this.pbxd = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pbxd)).BeginInit();
            this.SuspendLayout();
            // 
            // TEMPERATURA
            // 
            this.TEMPERATURA.AutoSize = true;
            this.TEMPERATURA.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.TEMPERATURA.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TEMPERATURA.ForeColor = System.Drawing.Color.Maroon;
            this.TEMPERATURA.Location = new System.Drawing.Point(296, 97);
            this.TEMPERATURA.Name = "TEMPERATURA";
            this.TEMPERATURA.Size = new System.Drawing.Size(244, 36);
            this.TEMPERATURA.TabIndex = 0;
            this.TEMPERATURA.Text = "TEMPERATURA";
            // 
            // lbCelsius
            // 
            this.lbCelsius.AutoSize = true;
            this.lbCelsius.BackColor = System.Drawing.SystemColors.Desktop;
            this.lbCelsius.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCelsius.ForeColor = System.Drawing.Color.Maroon;
            this.lbCelsius.Location = new System.Drawing.Point(222, 243);
            this.lbCelsius.Name = "lbCelsius";
            this.lbCelsius.Size = new System.Drawing.Size(135, 32);
            this.lbCelsius.TabIndex = 1;
            this.lbCelsius.Text = "CELCIUS";
            this.lbCelsius.Click += new System.EventHandler(this.label2_Click);
            // 
            // lbFarenheit
            // 
            this.lbFarenheit.AutoSize = true;
            this.lbFarenheit.BackColor = System.Drawing.SystemColors.Desktop;
            this.lbFarenheit.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbFarenheit.ForeColor = System.Drawing.Color.Maroon;
            this.lbFarenheit.Location = new System.Drawing.Point(222, 294);
            this.lbFarenheit.Name = "lbFarenheit";
            this.lbFarenheit.Size = new System.Drawing.Size(172, 32);
            this.lbFarenheit.TabIndex = 2;
            this.lbFarenheit.Text = "FARENHEIT";
            this.lbFarenheit.Click += new System.EventHandler(this.lbFarenheit_Click);
            // 
            // lbKelvin
            // 
            this.lbKelvin.AutoSize = true;
            this.lbKelvin.BackColor = System.Drawing.SystemColors.Desktop;
            this.lbKelvin.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbKelvin.ForeColor = System.Drawing.Color.Maroon;
            this.lbKelvin.Location = new System.Drawing.Point(222, 342);
            this.lbKelvin.Name = "lbKelvin";
            this.lbKelvin.Size = new System.Drawing.Size(114, 32);
            this.lbKelvin.TabIndex = 3;
            this.lbKelvin.Text = "KELVIN";
            // 
            // tbCelsius
            // 
            this.tbCelsius.BackColor = System.Drawing.SystemColors.InfoText;
            this.tbCelsius.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbCelsius.ForeColor = System.Drawing.Color.Maroon;
            this.tbCelsius.Location = new System.Drawing.Point(477, 237);
            this.tbCelsius.Name = "tbCelsius";
            this.tbCelsius.Size = new System.Drawing.Size(100, 38);
            this.tbCelsius.TabIndex = 4;
            this.tbCelsius.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.tbCelsius.TextChanged += new System.EventHandler(this.tbCelsius_TextChanged);
            // 
            // tbFarenheit
            // 
            this.tbFarenheit.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.tbFarenheit.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbFarenheit.ForeColor = System.Drawing.Color.Maroon;
            this.tbFarenheit.Location = new System.Drawing.Point(477, 288);
            this.tbFarenheit.Name = "tbFarenheit";
            this.tbFarenheit.Size = new System.Drawing.Size(100, 38);
            this.tbFarenheit.TabIndex = 5;
            this.tbFarenheit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // tbKelvin
            // 
            this.tbKelvin.BackColor = System.Drawing.SystemColors.MenuText;
            this.tbKelvin.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbKelvin.ForeColor = System.Drawing.Color.Maroon;
            this.tbKelvin.Location = new System.Drawing.Point(477, 336);
            this.tbKelvin.Name = "tbKelvin";
            this.tbKelvin.Size = new System.Drawing.Size(100, 38);
            this.tbKelvin.TabIndex = 6;
            this.tbKelvin.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btCalcular
            // 
            this.btCalcular.BackColor = System.Drawing.Color.Black;
            this.btCalcular.ForeColor = System.Drawing.Color.Maroon;
            this.btCalcular.Location = new System.Drawing.Point(285, 444);
            this.btCalcular.Name = "btCalcular";
            this.btCalcular.Size = new System.Drawing.Size(103, 49);
            this.btCalcular.TabIndex = 7;
            this.btCalcular.Text = "CALCULAR";
            this.btCalcular.UseVisualStyleBackColor = false;
            this.btCalcular.Click += new System.EventHandler(this.btCalcular_Click);
            // 
            // btLimpiar
            // 
            this.btLimpiar.BackColor = System.Drawing.SystemColors.Desktop;
            this.btLimpiar.ForeColor = System.Drawing.Color.Maroon;
            this.btLimpiar.Location = new System.Drawing.Point(456, 444);
            this.btLimpiar.Name = "btLimpiar";
            this.btLimpiar.Size = new System.Drawing.Size(103, 49);
            this.btLimpiar.TabIndex = 8;
            this.btLimpiar.Text = "LIMPIAR";
            this.btLimpiar.UseVisualStyleBackColor = false;
            this.btLimpiar.Click += new System.EventHandler(this.btLimpiar_Click);
            // 
            // pbxd
            // 
            this.pbxd.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pbxd.BackgroundImage")));
            this.pbxd.Location = new System.Drawing.Point(651, 39);
            this.pbxd.Name = "pbxd";
            this.pbxd.Size = new System.Drawing.Size(253, 217);
            this.pbxd.TabIndex = 9;
            this.pbxd.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(938, 726);
            this.Controls.Add(this.pbxd);
            this.Controls.Add(this.btLimpiar);
            this.Controls.Add(this.btCalcular);
            this.Controls.Add(this.tbKelvin);
            this.Controls.Add(this.tbFarenheit);
            this.Controls.Add(this.tbCelsius);
            this.Controls.Add(this.lbKelvin);
            this.Controls.Add(this.lbFarenheit);
            this.Controls.Add(this.lbCelsius);
            this.Controls.Add(this.TEMPERATURA);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbxd)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label TEMPERATURA;
        private System.Windows.Forms.Label lbCelsius;
        private System.Windows.Forms.Label lbFarenheit;
        private System.Windows.Forms.Label lbKelvin;
        private System.Windows.Forms.TextBox tbCelsius;
        private System.Windows.Forms.TextBox tbFarenheit;
        private System.Windows.Forms.TextBox tbKelvin;
        private System.Windows.Forms.Button btCalcular;
        private System.Windows.Forms.Button btLimpiar;
        private System.Windows.Forms.PictureBox pbxd;
    }
}

