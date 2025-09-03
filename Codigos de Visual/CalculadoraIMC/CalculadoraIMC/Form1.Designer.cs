namespace CalculadoraIMC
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
            peso = new Label();
            textBox1 = new TextBox();
            SuspendLayout();
            // 
            // peso
            // 
            peso.AccessibleName = "Peso (kg)";
            peso.AutoSize = true;
            peso.Location = new Point(367, 124);
            peso.Name = "peso";
            peso.Size = new Size(67, 20);
            peso.TabIndex = 0;
            peso.Text = "Peso(KG)";
            peso.Click += label1_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(488, 121);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(125, 27);
            textBox1.TabIndex = 1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1049, 450);
            Controls.Add(textBox1);
            Controls.Add(peso);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label peso;
        private TextBox textBox1;
    }
}
