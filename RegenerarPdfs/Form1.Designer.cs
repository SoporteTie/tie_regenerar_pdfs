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
            this.label5 = new System.Windows.Forms.Label();
            this.cbSiNoExisteArchivo = new System.Windows.Forms.ComboBox();
            this.chkCampoDeUsuario = new System.Windows.Forms.RadioButton();
            this.chkAnexo = new System.Windows.Forms.RadioButton();
            this.tbCampo = new System.Windows.Forms.TextBox();
            this.rtbLog = new System.Windows.Forms.RichTextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.cbTabla = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.tbKeyParam = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // chkDocNum
            // 
            this.chkDocNum.AutoSize = true;
            this.chkDocNum.Location = new System.Drawing.Point(21, 23);
            this.chkDocNum.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.chkDocNum.Name = "chkDocNum";
            this.chkDocNum.Size = new System.Drawing.Size(81, 20);
            this.chkDocNum.TabIndex = 1;
            this.chkDocNum.TabStop = true;
            this.chkDocNum.Text = "DocNum";
            this.chkDocNum.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.chkDocEntry);
            this.groupBox1.Controls.Add(this.chkDocNum);
            this.groupBox1.Location = new System.Drawing.Point(44, 132);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox1.Size = new System.Drawing.Size(267, 98);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Buscar por";
            // 
            // chkDocEntry
            // 
            this.chkDocEntry.AutoSize = true;
            this.chkDocEntry.Location = new System.Drawing.Point(21, 52);
            this.chkDocEntry.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.chkDocEntry.Name = "chkDocEntry";
            this.chkDocEntry.Size = new System.Drawing.Size(83, 20);
            this.chkDocEntry.TabIndex = 1;
            this.chkDocEntry.TabStop = true;
            this.chkDocEntry.Text = "DocEntry";
            this.chkDocEntry.UseVisualStyleBackColor = true;
            // 
            // rtbConsulta
            // 
            this.rtbConsulta.Location = new System.Drawing.Point(319, 87);
            this.rtbConsulta.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.rtbConsulta.Name = "rtbConsulta";
            this.rtbConsulta.Size = new System.Drawing.Size(396, 117);
            this.rtbConsulta.TabIndex = 3;
            this.rtbConsulta.Text = "";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(200, 364);
            this.button1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(147, 34);
            this.button1.TabIndex = 4;
            this.button1.Text = "Regenerar PDF\'s";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // tbReporte
            // 
            this.tbReporte.Location = new System.Drawing.Point(93, 36);
            this.tbReporte.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tbReporte.Name = "tbReporte";
            this.tbReporte.Size = new System.Drawing.Size(605, 22);
            this.tbReporte.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(19, 39);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(59, 16);
            this.label1.TabIndex = 6;
            this.label1.Text = "Ruta Rpt";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(327, 68);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(284, 16);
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
            this.groupBox2.Location = new System.Drawing.Point(16, 238);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox2.Size = new System.Drawing.Size(339, 119);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Adjuntar en";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(16, 84);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(136, 16);
            this.label5.TabIndex = 8;
            this.label5.Text = "Si el archivo no existe";
            // 
            // cbSiNoExisteArchivo
            // 
            this.cbSiNoExisteArchivo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbSiNoExisteArchivo.FormattingEnabled = true;
            this.cbSiNoExisteArchivo.Location = new System.Drawing.Point(171, 80);
            this.cbSiNoExisteArchivo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cbSiNoExisteArchivo.Name = "cbSiNoExisteArchivo";
            this.cbSiNoExisteArchivo.Size = new System.Drawing.Size(159, 24);
            this.cbSiNoExisteArchivo.TabIndex = 7;
            // 
            // chkCampoDeUsuario
            // 
            this.chkCampoDeUsuario.AutoSize = true;
            this.chkCampoDeUsuario.Location = new System.Drawing.Point(21, 52);
            this.chkCampoDeUsuario.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.chkCampoDeUsuario.Name = "chkCampoDeUsuario";
            this.chkCampoDeUsuario.Size = new System.Drawing.Size(140, 20);
            this.chkCampoDeUsuario.TabIndex = 1;
            this.chkCampoDeUsuario.TabStop = true;
            this.chkCampoDeUsuario.Text = "Campo De usuario";
            this.chkCampoDeUsuario.UseVisualStyleBackColor = true;
            // 
            // chkAnexo
            // 
            this.chkAnexo.AutoSize = true;
            this.chkAnexo.Location = new System.Drawing.Point(21, 23);
            this.chkAnexo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.chkAnexo.Name = "chkAnexo";
            this.chkAnexo.Size = new System.Drawing.Size(73, 20);
            this.chkAnexo.TabIndex = 1;
            this.chkAnexo.TabStop = true;
            this.chkAnexo.Text = "Anexos";
            this.chkAnexo.UseVisualStyleBackColor = true;
            // 
            // tbCampo
            // 
            this.tbCampo.Location = new System.Drawing.Point(179, 48);
            this.tbCampo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tbCampo.Name = "tbCampo";
            this.tbCampo.Size = new System.Drawing.Size(109, 22);
            this.tbCampo.TabIndex = 5;
            // 
            // rtbLog
            // 
            this.rtbLog.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.rtbLog.Location = new System.Drawing.Point(22, 414);
            this.rtbLog.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.rtbLog.Name = "rtbLog";
            this.rtbLog.Size = new System.Drawing.Size(714, 292);
            this.rtbLog.TabIndex = 3;
            this.rtbLog.Text = "";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(52, 394);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(30, 16);
            this.label3.TabIndex = 6;
            this.label3.Text = "Log";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(40, 68);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(47, 16);
            this.label4.TabIndex = 6;
            this.label4.Text = "Objeto";
            // 
            // cbTabla
            // 
            this.cbTabla.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbTabla.FormattingEnabled = true;
            this.cbTabla.Location = new System.Drawing.Point(93, 68);
            this.cbTabla.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cbTabla.Name = "cbTabla";
            this.cbTabla.Size = new System.Drawing.Size(159, 24);
            this.cbTabla.TabIndex = 7;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(19, 7);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(287, 16);
            this.label6.TabIndex = 6;
            this.label6.Text = "Ctrl + Shift + C para  configurar conexiones a BD";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(371, 261);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(112, 16);
            this.label7.TabIndex = 6;
            this.label7.Text = "Otros Parámetros";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(374, 287);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.Size = new System.Drawing.Size(341, 108);
            this.dataGridView1.TabIndex = 8;
            // 
            // tbKeyParam
            // 
            this.tbKeyParam.Location = new System.Drawing.Point(487, 229);
            this.tbKeyParam.Margin = new System.Windows.Forms.Padding(4);
            this.tbKeyParam.Name = "tbKeyParam";
            this.tbKeyParam.Size = new System.Drawing.Size(149, 22);
            this.tbKeyParam.TabIndex = 5;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(371, 232);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(133, 20);
            this.label8.TabIndex = 8;
            this.label8.Text = "Parámetro clave";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(749, 721);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cbTabla);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.tbKeyParam);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tbReporte);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.rtbLog);
            this.Controls.Add(this.rtbConsulta);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "Form1";
            this.Text = "Form1";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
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
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cbSiNoExisteArchivo;
        private System.Windows.Forms.ComboBox cbTabla;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox tbKeyParam;
        private System.Windows.Forms.Label label8;
    }
}

