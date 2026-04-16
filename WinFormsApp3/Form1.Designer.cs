namespace WinFormsApp3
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
            lblStatus = new Label();
            flowLayoutLetters = new FlowLayoutPanel();
            btnNewGame = new Button();
            btnGuess = new Button();
            SuspendLayout();
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblStatus.Location = new Point(48, 34);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(157, 21);
            lblStatus.TabIndex = 0;
            lblStatus.Text = "Нажми \"Новая игра\"";
            // 
            // flowLayoutLetters
            // 
            flowLayoutLetters.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowLayoutLetters.BackColor = SystemColors.ControlDark;
            flowLayoutLetters.Location = new Point(48, 82);
            flowLayoutLetters.Name = "flowLayoutLetters";
            flowLayoutLetters.Size = new Size(300, 60);
            flowLayoutLetters.TabIndex = 1;
            // 
            // btnNewGame
            // 
            btnNewGame.Location = new Point(48, 186);
            btnNewGame.Name = "btnNewGame";
            btnNewGame.Size = new Size(120, 40);
            btnNewGame.TabIndex = 2;
            btnNewGame.Text = "Новая игра";
            btnNewGame.UseVisualStyleBackColor = true;
            btnNewGame.Click += btnNewGame_Click;
            // 
            // btnGuess
            // 
            btnGuess.Location = new Point(228, 186);
            btnGuess.Name = "btnGuess";
            btnGuess.Size = new Size(120, 40);
            btnGuess.TabIndex = 3;
            btnGuess.Text = "Угадать";
            btnGuess.UseVisualStyleBackColor = true;
            btnGuess.Click += btnGuess_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnGuess);
            Controls.Add(btnNewGame);
            Controls.Add(flowLayoutLetters);
            Controls.Add(lblStatus);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblStatus;
        private FlowLayoutPanel flowLayoutLetters;
        private Button btnNewGame;
        private Button btnGuess;
    }
}
