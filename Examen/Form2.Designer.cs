namespace Examen
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Textnota1 = new TextBox();
            Textnota3 = new TextBox();
            Textnota2 = new TextBox();
            button1 = new Button();
            SuspendLayout();
            // 
            // Textnota1
            // 
            Textnota1.Location = new Point(516, 107);
            Textnota1.Name = "Textnota1";
            Textnota1.Size = new Size(125, 27);
            Textnota1.TabIndex = 1;
            // 
            // Textnota3
            // 
            Textnota3.Location = new Point(516, 240);
            Textnota3.Name = "Textnota3";
            Textnota3.Size = new Size(125, 27);
            Textnota3.TabIndex = 2;
            // 
            // Textnota2
            // 
            Textnota2.Location = new Point(516, 173);
            Textnota2.Name = "Textnota2";
            Textnota2.Size = new Size(125, 27);
            Textnota2.TabIndex = 3;
            // 
            // button1
            // 
            button1.Location = new Point(289, 171);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 4;
            button1.Text = "Calcular";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(Textnota2);
            Controls.Add(Textnota3);
            Controls.Add(Textnota1);
            Name = "Form2";
            Text = "f4";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox Textnota1;
        private TextBox Textnota3;
        private TextBox Textnota2;
        private Button button1;
    }
}