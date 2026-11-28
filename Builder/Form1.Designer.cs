namespace Builder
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
            lblClones = new System.Windows.Forms.Label();
            lblMonitor = new System.Windows.Forms.Label();
            textBox1 = new TextBox();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            textBox2 = new TextBox();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new System.Drawing.Point(20, 38);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.BackColor = System.Drawing.Color.White;
            textBox1.ReadOnly = true;
            textBox1.Size = new System.Drawing.Size(400, 262);
            textBox1.TabIndex = 0;
            // 
            // button1
            // 
            button1.Location = new System.Drawing.Point(20, 314);
            button1.Name = "button1";
            button1.Size = new System.Drawing.Size(126, 34);
            button1.TabIndex = 1;
            button1.Text = "Gaming";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new System.Drawing.Point(157, 314);
            button2.Name = "button2";
            button2.Size = new System.Drawing.Size(126, 34);
            button2.TabIndex = 2;
            button2.Text = "Office";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new System.Drawing.Point(294, 314);
            button3.Name = "button3";
            button3.Size = new System.Drawing.Size(126, 34);
            button3.TabIndex = 3;
            button3.Text = "Designer";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Location = new System.Drawing.Point(440, 314);
            button4.Name = "button4";
            button4.Size = new System.Drawing.Size(180, 34);
            button4.TabIndex = 4;
            button4.Text = "Clone";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // textBox2
            // 
            textBox2.Location = new System.Drawing.Point(440, 38);
            textBox2.Multiline = true;
            textBox2.Name = "textBox2";
            textBox2.BackColor = System.Drawing.Color.White;
            textBox2.ReadOnly = true;
            textBox2.ScrollBars = ScrollBars.Vertical;
            textBox2.Size = new System.Drawing.Size(180, 262);
            textBox2.TabIndex = 5;
            // 
            // lblMonitor
            // 
            lblMonitor.AutoSize = true;
            lblMonitor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblMonitor.Location = new System.Drawing.Point(20, 16);
            lblMonitor.Name = "lblMonitor";
            lblMonitor.Text = "Монітор";
            // 
            // lblClones
            // 
            lblClones.AutoSize = true;
            lblClones.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblClones.Location = new System.Drawing.Point(440, 16);
            lblClones.Name = "lblClones";
            lblClones.Text = "Клони";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(640, 368);
            Controls.Add(lblClones);
            Controls.Add(lblMonitor);
            Controls.Add(textBox2);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(textBox1);
            Name = "Form1";
            Text = "Збирання моніторів";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private System.Windows.Forms.Label lblClones;
        private System.Windows.Forms.Label lblMonitor;

        private TextBox textBox1;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private TextBox textBox2;
    }
}
