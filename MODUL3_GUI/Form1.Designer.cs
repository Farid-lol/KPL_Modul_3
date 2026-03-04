namespace MODUL3_GUI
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
            confrim = new Button();
            input = new TextBox();
            output = new TextBox();
            SuspendLayout();
            // 
            // confrim
            // 
            confrim.Location = new Point(579, 131);
            confrim.Name = "confrim";
            confrim.Size = new Size(150, 46);
            confrim.TabIndex = 0;
            confrim.Text = "confrim";
            confrim.UseVisualStyleBackColor = true;
            confrim.Click += confrim_Click;
            // 
            // input
            // 
            input.Location = new Point(339, 135);
            input.Name = "input";
            input.Size = new Size(200, 39);
            input.TabIndex = 1;
            // 
            // output
            // 
            output.Location = new Point(339, 238);
            output.Name = "output";
            output.Size = new Size(200, 39);
            output.TabIndex = 2;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(output);
            Controls.Add(input);
            Controls.Add(confrim);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button confrim;
        
        private TextBox input;
        string inputValue ;
        private TextBox output;
    }
}
