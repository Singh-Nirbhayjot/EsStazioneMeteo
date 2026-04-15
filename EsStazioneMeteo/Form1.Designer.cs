namespace EsStazioneMeteo
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtNumeroStazione = new TextBox();
            label1 = new Label();
            label2 = new Label();
            txtBarometro = new TextBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            lstDati = new ListBox();
            label7 = new Label();
            btnAggiungi = new Button();
            btnPiovuto = new Button();
            btnReset = new Button();
            txtTemp0000 = new TextBox();
            txtPluviometro = new TextBox();
            txtIgrometro = new TextBox();
            txtAnemometro = new TextBox();
            btnReport = new Button();
            label8 = new Label();
            label9 = new Label();
            txtTemp0600 = new TextBox();
            label10 = new Label();
            txtTemp1200 = new TextBox();
            label11 = new Label();
            txtTemp1800 = new TextBox();
            btnVisualizza = new Button();
            lblGiorno = new Label();
            SuspendLayout();
            // 
            // txtNumeroStazione
            // 
            txtNumeroStazione.Location = new Point(46, 32);
            txtNumeroStazione.Name = "txtNumeroStazione";
            txtNumeroStazione.Size = new Size(64, 27);
            txtNumeroStazione.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(22, 9);
            label1.Name = "label1";
            label1.Size = new Size(122, 20);
            label1.TabIndex = 1;
            label1.Text = "Numero stazione";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 126);
            label2.Name = "label2";
            label2.Size = new Size(80, 20);
            label2.TabIndex = 3;
            label2.Text = "Barometro";
            // 
            // txtBarometro
            // 
            txtBarometro.Location = new Point(98, 126);
            txtBarometro.Name = "txtBarometro";
            txtBarometro.Size = new Size(63, 27);
            txtBarometro.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(51, 173);
            label3.Name = "label3";
            label3.Size = new Size(93, 20);
            label3.TabIndex = 5;
            label3.Text = "Temperature";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(21, 441);
            label4.Name = "label4";
            label4.Size = new Size(89, 20);
            label4.TabIndex = 7;
            label4.Text = "Pluviometro";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(220, 82);
            label5.Name = "label5";
            label5.Size = new Size(76, 20);
            label5.TabIndex = 9;
            label5.Text = "Igrometro";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(220, 151);
            label6.Name = "label6";
            label6.Size = new Size(97, 20);
            label6.TabIndex = 11;
            label6.Text = "Anemometro";
            // 
            // lstDati
            // 
            lstDati.FormattingEnabled = true;
            lstDati.HorizontalScrollbar = true;
            lstDati.Location = new Point(413, 23);
            lstDati.Name = "lstDati";
            lstDati.Size = new Size(455, 444);
            lstDati.TabIndex = 12;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(220, 8);
            label7.Name = "label7";
            label7.Size = new Size(129, 20);
            label7.TabIndex = 13;
            label7.Text = "STAZIONE METEO";
            // 
            // btnAggiungi
            // 
            btnAggiungi.Location = new Point(237, 234);
            btnAggiungi.Name = "btnAggiungi";
            btnAggiungi.Size = new Size(122, 29);
            btnAggiungi.TabIndex = 14;
            btnAggiungi.Text = "Aggiungi Dati";
            btnAggiungi.UseVisualStyleBackColor = true;
            btnAggiungi.Click += btnAggiungi_Click;
            // 
            // btnPiovuto
            // 
            btnPiovuto.Location = new Point(774, 481);
            btnPiovuto.Name = "btnPiovuto";
            btnPiovuto.Size = new Size(94, 29);
            btnPiovuto.TabIndex = 15;
            btnPiovuto.Text = "Piovuto?";
            btnPiovuto.UseVisualStyleBackColor = true;
            btnPiovuto.Click += btnPiovuto_Click;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(413, 481);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(94, 29);
            btnReset.TabIndex = 16;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // txtTemp0000
            // 
            txtTemp0000.Location = new Point(98, 211);
            txtTemp0000.Name = "txtTemp0000";
            txtTemp0000.Size = new Size(64, 27);
            txtTemp0000.TabIndex = 17;
            // 
            // txtPluviometro
            // 
            txtPluviometro.Location = new Point(21, 464);
            txtPluviometro.Name = "txtPluviometro";
            txtPluviometro.Size = new Size(163, 27);
            txtPluviometro.TabIndex = 18;
            // 
            // txtIgrometro
            // 
            txtIgrometro.Location = new Point(220, 105);
            txtIgrometro.Name = "txtIgrometro";
            txtIgrometro.Size = new Size(163, 27);
            txtIgrometro.TabIndex = 19;
            // 
            // txtAnemometro
            // 
            txtAnemometro.Location = new Point(220, 174);
            txtAnemometro.Name = "txtAnemometro";
            txtAnemometro.Size = new Size(163, 27);
            txtAnemometro.TabIndex = 20;
            // 
            // btnReport
            // 
            btnReport.Location = new Point(599, 481);
            btnReport.Name = "btnReport";
            btnReport.Size = new Size(94, 29);
            btnReport.TabIndex = 21;
            btnReport.Text = "Report";
            btnReport.UseVisualStyleBackColor = true;
            btnReport.Click += btnReport_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(21, 214);
            label8.Name = "label8";
            label8.Size = new Size(44, 20);
            label8.TabIndex = 22;
            label8.Text = "00:00";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(21, 282);
            label9.Name = "label9";
            label9.Size = new Size(44, 20);
            label9.TabIndex = 24;
            label9.Text = "06:00";
            // 
            // txtTemp0600
            // 
            txtTemp0600.Location = new Point(98, 279);
            txtTemp0600.Name = "txtTemp0600";
            txtTemp0600.Size = new Size(64, 27);
            txtTemp0600.TabIndex = 23;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(21, 342);
            label10.Name = "label10";
            label10.Size = new Size(44, 20);
            label10.TabIndex = 26;
            label10.Text = "12:00";
            // 
            // txtTemp1200
            // 
            txtTemp1200.Location = new Point(98, 339);
            txtTemp1200.Name = "txtTemp1200";
            txtTemp1200.Size = new Size(64, 27);
            txtTemp1200.TabIndex = 25;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(21, 401);
            label11.Name = "label11";
            label11.Size = new Size(44, 20);
            label11.TabIndex = 28;
            label11.Text = "18:00";
            // 
            // txtTemp1800
            // 
            txtTemp1800.Location = new Point(98, 398);
            txtTemp1800.Name = "txtTemp1800";
            txtTemp1800.Size = new Size(64, 27);
            txtTemp1800.TabIndex = 27;
            // 
            // btnVisualizza
            // 
            btnVisualizza.Location = new Point(237, 316);
            btnVisualizza.Name = "btnVisualizza";
            btnVisualizza.Size = new Size(122, 29);
            btnVisualizza.TabIndex = 29;
            btnVisualizza.Text = "Visualizza";
            btnVisualizza.UseVisualStyleBackColor = true;
            btnVisualizza.Click += btnVisualizza_Click;
            // 
            // lblGiorno
            // 
            lblGiorno.AutoSize = true;
            lblGiorno.Location = new Point(220, 39);
            lblGiorno.Name = "lblGiorno";
            lblGiorno.Size = new Size(57, 20);
            lblGiorno.TabIndex = 30;
            lblGiorno.Text = "Giorno:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(880, 522);
            Controls.Add(lblGiorno);
            Controls.Add(btnVisualizza);
            Controls.Add(label11);
            Controls.Add(txtTemp1800);
            Controls.Add(label10);
            Controls.Add(txtTemp1200);
            Controls.Add(label9);
            Controls.Add(txtTemp0600);
            Controls.Add(label8);
            Controls.Add(btnReport);
            Controls.Add(txtAnemometro);
            Controls.Add(txtIgrometro);
            Controls.Add(txtPluviometro);
            Controls.Add(txtTemp0000);
            Controls.Add(btnReset);
            Controls.Add(btnPiovuto);
            Controls.Add(btnAggiungi);
            Controls.Add(label7);
            Controls.Add(lstDati);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtBarometro);
            Controls.Add(label1);
            Controls.Add(txtNumeroStazione);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNumeroStazione;
        private Label label1;
        private Label label2;
        private TextBox txtBarometro;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private ListBox lstDati;
        private Label label7;
        private Button btnAggiungi;
        private Button btnPiovuto;
        private Button btnReset;
        private TextBox txtTemp0000;
        private TextBox txtPluviometro;
        private TextBox txtIgrometro;
        private TextBox txtAnemometro;
        private Button btnReport;
        private Label label8;
        private Label label9;
        private TextBox txtTemp0600;
        private Label label10;
        private TextBox txtTemp1200;
        private Label label11;
        private TextBox txtTemp1800;
        private Button btnVisualizza;
        private Label lblGiorno;
    }
}
