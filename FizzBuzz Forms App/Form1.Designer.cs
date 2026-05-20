namespace FizzBuzz_Forms_App
{
    partial class Form1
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
            this.BtnRunFizzBuzz = new System.Windows.Forms.Button();
            this.TxtBoxOutput = new System.Windows.Forms.TextBox();
            this.BtnExit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // BtnRunFizzBuzz
            // 
            this.BtnRunFizzBuzz.Location = new System.Drawing.Point(278, 12);
            this.BtnRunFizzBuzz.Name = "BtnRunFizzBuzz";
            this.BtnRunFizzBuzz.Size = new System.Drawing.Size(110, 49);
            this.BtnRunFizzBuzz.TabIndex = 0;
            this.BtnRunFizzBuzz.Text = "Kör FizzBuzz";
            this.BtnRunFizzBuzz.UseVisualStyleBackColor = true;
            this.BtnRunFizzBuzz.Click += new System.EventHandler(this.BtnRunFizzBuzz_Click);
            // 
            // TxtBoxOutput
            // 
            this.TxtBoxOutput.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtBoxOutput.Location = new System.Drawing.Point(12, 12);
            this.TxtBoxOutput.Multiline = true;
            this.TxtBoxOutput.Name = "TxtBoxOutput";
            this.TxtBoxOutput.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.TxtBoxOutput.Size = new System.Drawing.Size(244, 401);
            this.TxtBoxOutput.TabIndex = 1;
            // 
            // BtnExit
            // 
            this.BtnExit.Location = new System.Drawing.Point(278, 78);
            this.BtnExit.Name = "BtnExit";
            this.BtnExit.Size = new System.Drawing.Size(113, 50);
            this.BtnExit.TabIndex = 2;
            this.BtnExit.Text = "Avsluta";
            this.BtnExit.UseVisualStyleBackColor = true;
            this.BtnExit.Click += new System.EventHandler(this.BtnExit_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(408, 450);
            this.Controls.Add(this.BtnExit);
            this.Controls.Add(this.TxtBoxOutput);
            this.Controls.Add(this.BtnRunFizzBuzz);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button BtnRunFizzBuzz;
        private System.Windows.Forms.TextBox TxtBoxOutput;
        private System.Windows.Forms.Button BtnExit;
    }
}

