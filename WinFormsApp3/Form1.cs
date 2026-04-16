using System;
using System.Windows.Forms;

namespace WinFormsApp3
{
    public partial class Form1 : Form
    {
        private string secretWord = "";
        private TextBox[] letterBoxes;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnNewGame_Click(object sender, EventArgs e)
        {
            string[] words = { "КОТ", "ДОМ", "МИР", "ЛЕС", "СОЛНЦЕ", "МАШИНА" };

            Random random = new Random();
            secretWord = words[random.Next(words.Length)];

            flowLayoutLetters.Controls.Clear();

            letterBoxes = new TextBox[secretWord.Length];

            for (int i = 0; i < secretWord.Length; i++)
            {
                TextBox txt = new TextBox();
                txt.Name = "txtLetter" + i;
                txt.Width = 40;
                txt.Height = 40;
                txt.TextAlign = HorizontalAlignment.Center;
                txt.Font = new System.Drawing.Font("Microsoft Sans Serif", 14);
                txt.MaxLength = 1;
                txt.Text = "";

                flowLayoutLetters.Controls.Add(txt);
                letterBoxes[i] = txt;
            }

            lblStatus.Text = $"Загадано слово из {secretWord.Length} букв. Введите буквы и нажмите 'Угадать'";
        }

        private void btnGuess_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(secretWord))
            {
                lblStatus.Text = "Сначала нажми 'Новая игра'!";
                return;
            }

            bool allCorrect = true;

            for (int i = 0; i < secretWord.Length; i++)
            {
                string userLetter = letterBoxes[i].Text.ToUpper();
                string correctLetter = secretWord[i].ToString();

                if (userLetter == correctLetter)
                {
                    letterBoxes[i].BackColor = System.Drawing.Color.LightGreen;
                }
                else
                {
                    letterBoxes[i].Text = "";
                    letterBoxes[i].BackColor = System.Drawing.Color.LightPink;
                    allCorrect = false;
                }
            }

            if (allCorrect)
            {
                lblStatus.Text = $"Поздравляю! Ты угадал слово: {secretWord}";
                MessageBox.Show($"Победа! Слово: {secretWord}", "Поздравляем!",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                lblStatus.Text = "Не все буквы угаданы. Попробуй ещё раз!";
            }
        }
    }
}
