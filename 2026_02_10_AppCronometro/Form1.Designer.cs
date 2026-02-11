namespace _2026_02_10_AppCronometro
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
            components = new System.ComponentModel.Container();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            btnResetear = new Button();
            label1 = new Label();
            label2 = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            btnIniciar = new Button();
            btnDetener = new Button();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.FromArgb(0, 64, 0);
            textBox1.Font = new Font("Verdana", 19.8000011F, FontStyle.Bold);
            textBox1.ForeColor = Color.Black;
            textBox1.Location = new Point(22, 12);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(66, 48);
            textBox1.TabIndex = 0;
            // 
            // textBox2
            // 
            textBox2.BackColor = Color.FromArgb(0, 64, 0);
            textBox2.Font = new Font("Verdana", 19.8000011F, FontStyle.Bold);
            textBox2.Location = new Point(120, 12);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(66, 48);
            textBox2.TabIndex = 1;
            // 
            // textBox3
            // 
            textBox3.BackColor = Color.FromArgb(0, 64, 0);
            textBox3.Font = new Font("Verdana", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox3.Location = new Point(218, 12);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(76, 29);
            textBox3.TabIndex = 2;
            textBox3.TextChanged += textBox3_TextChanged;
            // 
            // btnResetear
            // 
            btnResetear.Location = new Point(319, 82);
            btnResetear.Name = "btnResetear";
            btnResetear.Size = new Size(86, 29);
            btnResetear.TabIndex = 5;
            btnResetear.Text = "RESETEAR";
            btnResetear.UseVisualStyleBackColor = true;
            btnResetear.Click += btnResetear_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(94, 23);
            label1.Name = "label1";
            label1.Size = new Size(20, 31);
            label1.TabIndex = 6;
            label1.Text = ":";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(192, 12);
            label2.Name = "label2";
            label2.Size = new Size(20, 31);
            label2.TabIndex = 7;
            label2.Text = ":";
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // btnIniciar
            // 
            btnIniciar.Location = new Point(319, 12);
            btnIniciar.Name = "btnIniciar";
            btnIniciar.Size = new Size(86, 29);
            btnIniciar.TabIndex = 8;
            btnIniciar.Text = "INICIAR";
            btnIniciar.UseVisualStyleBackColor = true;
            btnIniciar.Click += btnIniciar_Click_1;
            // 
            // btnDetener
            // 
            btnDetener.Location = new Point(319, 47);
            btnDetener.Name = "btnDetener";
            btnDetener.Size = new Size(86, 29);
            btnDetener.TabIndex = 9;
            btnDetener.Text = "DETENER";
            btnDetener.UseVisualStyleBackColor = true;
            btnDetener.Click += btnDetener_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 7.8F);
            label3.Location = new Point(22, 72);
            label3.Name = "label3";
            label3.Size = new Size(50, 17);
            label3.TabIndex = 10;
            label3.Text = "HORAS";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 7.8F);
            label4.Location = new Point(120, 72);
            label4.Name = "label4";
            label4.Size = new Size(65, 17);
            label4.TabIndex = 11;
            label4.Text = "MINUTOS";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 7.8F);
            label5.Location = new Point(218, 44);
            label5.Name = "label5";
            label5.Size = new Size(76, 17);
            label5.TabIndex = 12;
            label5.Text = "SEGUNDOS";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonFace;
            ClientSize = new Size(412, 116);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(btnDetener);
            Controls.Add(btnIniciar);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnResetear);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Name = "Form1";
            Text = "Alarma";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private Button button1;
        private Button button2;
        private Button btnResetear;
        private Label label1;
        private Label label2;
        private System.Windows.Forms.Timer timer1;
        private Button btnIniciar;
        private Button btnDetener;
        private Label label3;
        private Label label4;
        private Label label5;
    }
}
