namespace Cronometro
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
            lblCronometro = new Label();
            btnIniciar = new Button();
            btnReiniciar = new Button();
            btnDetener = new Button();
            tmrCronometro = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // lblCronometro
            // 
            lblCronometro.AutoSize = true;
            lblCronometro.Font = new Font("Cambria", 48F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCronometro.Location = new Point(60, 40);
            lblCronometro.Name = "lblCronometro";
            lblCronometro.Size = new Size(302, 112);
            lblCronometro.TabIndex = 0;
            lblCronometro.Text = "00:00";
            // 
            // btnIniciar
            // 
            btnIniciar.Location = new Point(60, 214);
            btnIniciar.Name = "btnIniciar";
            btnIniciar.Size = new Size(112, 34);
            btnIniciar.TabIndex = 1;
            btnIniciar.Text = "Iniciar";
            btnIniciar.UseVisualStyleBackColor = true;
            btnIniciar.Click += btnIniciar_Click;
            // 
            // btnReiniciar
            // 
            btnReiniciar.Location = new Point(250, 214);
            btnReiniciar.Name = "btnReiniciar";
            btnReiniciar.Size = new Size(112, 34);
            btnReiniciar.TabIndex = 2;
            btnReiniciar.Text = "Reset";
            btnReiniciar.UseVisualStyleBackColor = true;
            btnReiniciar.Click += btnReiniciar_Click;
            // 
            // btnDetener
            // 
            btnDetener.Location = new Point(156, 281);
            btnDetener.Name = "btnDetener";
            btnDetener.Size = new Size(112, 34);
            btnDetener.TabIndex = 3;
            btnDetener.Text = "Stop";
            btnDetener.UseVisualStyleBackColor = true;
            btnDetener.Click += btnDetener_Click;
            // 
            // tmrCronometro
            // 
            tmrCronometro.Interval = 200;
            tmrCronometro.Tick += tmrCronometro_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(428, 367);
            Controls.Add(btnDetener);
            Controls.Add(btnReiniciar);
            Controls.Add(btnIniciar);
            Controls.Add(lblCronometro);
            Name = "Form1";
            Text = "Cronometro";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCronometro;
        private Button btnIniciar;
        private Button btnReiniciar;
        private Button btnDetener;
        private System.Windows.Forms.Timer tmrCronometro;
    }
}
