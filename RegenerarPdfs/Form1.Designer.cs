namespace RegenerarPdfs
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
            this.chkDocNum = new System.Windows.Forms.RadioButton();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.chkDocEntry = new System.Windows.Forms.RadioButton();
            this.rtbConsulta = new System.Windows.Forms.RichTextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.tbReporte = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.chkCampoDeUsuario = new System.Windows.Forms.RadioButton();
            this.chkAnexo = new System.Windows.Forms.RadioButton();
            this.tbCampo = new System.Windows.Forms.TextBox();
            this.rtbLog = new System.Windows.Forms.RichTextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.tbTabla = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cbSiNoExisteArchivo = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // chkDocNum
            // 
            this.chkDocNum.AutoSize = true;
            this.chkDocNum.Location = new System.Drawing.Point(16, 19);
            this.chkDocNum.Name = "chkDocNum";
            this.chkDocNum.Size = new System.Drawing.Size(67, 17);
            this.chkDocNum.TabIndex = 1;
            this.chkDocNum.TabStop = true;
            this.chkDocNum.Text = "DocNum";
            this.chkDocNum.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.chkDocEntry);
            this.groupBox1.Controls.Add(this.chkDocNum);
            this.groupBox1.Location = new System.Drawing.Point(33, 107);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(200, 80);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Buscar por";
            // 
            // chkDocEntry
            // 
            this.chkDocEntry.AutoSize = true;
            this.chkDocEntry.Location = new System.Drawing.Point(16, 42);
            this.chkDocEntry.Name = "chkDocEntry";
            this.chkDocEntry.Size = new System.Drawing.Size(69, 17);
            this.chkDocEntry.TabIndex = 1;
            this.chkDocEntry.TabStop = true;
            this.chkDocEntry.Text = "DocEntry";
            this.chkDocEntry.UseVisualStyleBackColor = true;
            // 
            // rtbConsulta
            // 
            this.rtbConsulta.Location = new System.Drawing.Point(239, 71);
            this.rtbConsulta.Name = "rtbConsulta";
            this.rtbConsulta.Size = new System.Drawing.Size(314, 96);
            this.rtbConsulta.TabIndex = 3;
            this.rtbConsulta.Text = "";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(441, 189);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(112, 40);
            this.button1.TabIndex = 4;
            this.button1.Text = "Regenerar PDF\'s";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // tbReporte
            // 
            this.tbReporte.Location = new System.Drawing.Point(70, 29);
            this.tbReporte.Name = "tbReporte";
            this.tbReporte.Size = new System.Drawing.Size(455, 20);
            this.tbReporte.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(14, 32);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(50, 13);
            this.label1.TabIndex = 6;
            this.label1.Text = "Ruta Rpt";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(245, 55);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(223, 13);
            this.label2.TabIndex = 6;
            this.label2.Text = "Consulta o documentos (separados por coma)";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.cbSiNoExisteArchivo);
            this.groupBox2.Controls.Add(this.chkCampoDeUsuario);
            this.groupBox2.Controls.Add(this.chkAnexo);
            this.groupBox2.Controls.Add(this.tbCampo);
            this.groupBox2.Location = new System.Drawing.Point(12, 193);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(254, 97);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Adjuntar en";
            // 
            // chkCampoDeUsuario
            // 
            this.chkCampoDeUsuario.AutoSize = true;
            this.chkCampoDeUsuario.Location = new System.Drawing.Point(16, 42);
            this.chkCampoDeUsuario.Name = "chkCampoDeUsuario";
            this.chkCampoDeUsuario.Size = new System.Drawing.Size(112, 17);
            this.chkCampoDeUsuario.TabIndex = 1;
            this.chkCampoDeUsuario.TabStop = true;
            this.chkCampoDeUsuario.Text = "Campo De usuario";
            this.chkCampoDeUsuario.UseVisualStyleBackColor = true;
            // 
            // chkAnexo
            // 
            this.chkAnexo.AutoSize = true;
            this.chkAnexo.Location = new System.Drawing.Point(16, 19);
            this.chkAnexo.Name = "chkAnexo";
            this.chkAnexo.Size = new System.Drawing.Size(60, 17);
            this.chkAnexo.TabIndex = 1;
            this.chkAnexo.TabStop = true;
            this.chkAnexo.Text = "Anexos";
            this.chkAnexo.UseVisualStyleBackColor = true;
            // 
            // tbCampo
            // 
            this.tbCampo.Location = new System.Drawing.Point(134, 39);
            this.tbCampo.Name = "tbCampo";
            this.tbCampo.Size = new System.Drawing.Size(83, 20);
            this.tbCampo.TabIndex = 5;
            // 
            // rtbLog
            // 
            this.rtbLog.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.rtbLog.Location = new System.Drawing.Point(33, 321);
            this.rtbLog.Name = "rtbLog";
            this.rtbLog.Size = new System.Drawing.Size(504, 79);
            this.rtbLog.TabIndex = 3;
            this.rtbLog.Text = "";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(46, 305);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(25, 13);
            this.label3.TabIndex = 6;
            this.label3.Text = "Log";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // tbTabla
            // 
            this.tbTabla.Location = new System.Drawing.Point(70, 55);
            this.tbTabla.Name = "tbTabla";
            this.tbTabla.Size = new System.Drawing.Size(60, 20);
            this.tbTabla.TabIndex = 5;
            this.tbTabla.TabStop = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(30, 55);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(34, 13);
            this.label4.TabIndex = 6;
            this.label4.Text = "Tabla";
            // 
            // cbSiNoExisteArchivo
            // 
            this.cbSiNoExisteArchivo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbSiNoExisteArchivo.FormattingEnabled = true;
            this.cbSiNoExisteArchivo.Location = new System.Drawing.Point(128, 65);
            this.cbSiNoExisteArchivo.Name = "cbSiNoExisteArchivo";
            this.cbSiNoExisteArchivo.Size = new System.Drawing.Size(120, 21);
            this.cbSiNoExisteArchivo.TabIndex = 7;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(12, 68);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(110, 13);
            this.label5.TabIndex = 8;
            this.label5.Text = "Si el archivo no existe";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(562, 412);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.tbTabla);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tbReporte);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.rtbLog);
            this.Controls.Add(this.rtbConsulta);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.RadioButton chkDocNum;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RichTextBox rtbConsulta;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox tbReporte;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RadioButton chkDocEntry;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton chkCampoDeUsuario;
        private System.Windows.Forms.RadioButton chkAnexo;
        private System.Windows.Forms.TextBox tbCampo;
        private System.Windows.Forms.RichTextBox rtbLog;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tbTabla;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cbSiNoExisteArchivo;
    }
}

