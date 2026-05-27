namespace Examen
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
            button1 = new Button();
            Textusuario = new TextBox();
            Textcontra = new TextBox();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(210, 153);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 0;
            button1.Text = "Ingresar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Textusuario
            // 
            Textusuario.Location = new Point(475, 91);
            Textusuario.Name = "Textusuario";
            Textusuario.Size = new Size(125, 27);
            Textusuario.TabIndex = 1;
            // 
            // Textcontra
            // 
            Textcontra.Location = new Point(475, 207);
            Textcontra.Name = "Textcontra";
            Textcontra.Size = new Size(125, 27);
            Textcontra.TabIndex = 2;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(Textcontra);
            Controls.Add(Textusuario);
            Controls.Add(button1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private TextBox Textusuario;
        private TextBox Textcontra;
    }
}
