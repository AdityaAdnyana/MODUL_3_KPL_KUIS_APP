using System.Drawing.Printing;
using System.Runtime.CompilerServices;

namespace QuizApp
{
    public partial class Form1 : Form
    {

        int currentQuestionIndex = -1;
        String[][] quizData = new String[][]
        {
            new String[] //FORMAT: Question, Correct Answer, Option A, Option B, Option C, Option D 
            {
                "Nama ibu kota Bali",
                "A",
                "A) Denpasar",
                "B) Tabanan",
                "C) Surabaya",
                "D) Kuta"
            },
            new String[]

            {
                "3 + 3 = ...",
                "D",
                "A) 3",
                "B) 4",
                "C) 5",
                "D) 6"
            },

            new String[] {
                "Top 1 Anime di AnimeList",
                "C",
                "A) One Piece",
                "B) Naruto",
                "C) Sousou no Frieren",
                "D) Fullmetal Alchemist: Brotherhood",
            },

            new String[] {
                "Aura level pembuat quiz",
                "A",
                "A) Tak Hingga",
                "B) 9999...",
                "C) 10000...",
                "D) 9998...",
            }
        };



        public Form1()
        {
            InitializeComponent();
            labelAnswer.Text = "Hayo, Dipikir Secara Logika";
            initializeQuiz();
        }


        private void initializeQuiz()
        {


            int quizCount = quizData.Length;

            int i = 0;
            while (i == currentQuestionIndex)
            {
                i = Random.Shared.Next(quizCount);
                i = Random.Shared.Next(quizCount);
            }

            currentQuestionIndex = i;

            labelQuestion.Text = quizData[i][0];
            buttonA.Text = quizData[i][2];
            buttonB.Text = quizData[i][3];
            buttonC.Text = quizData[i][4];
            buttonD.Text = quizData[i][5];
        }

        private async Task AnswerChecker(String answer)
        {

            string selectedOption = answer;
            if (selectedOption == quizData[currentQuestionIndex][1])
            {
                labelAnswer.Text = "Jawaban benar!";
            }
            else
            {
                labelAnswer.Text = "Jawaban salah! Jawaban: " + quizData[currentQuestionIndex][1];
            }

            initializeQuiz();

        }


        private void buttonA_Click(object sender, EventArgs e)
        {
            AnswerChecker("A");
        }

        private void buttonB_Click(object sender, EventArgs e)
        {
            AnswerChecker("B");
        }

        private void buttonC_Click(object sender, EventArgs e)
        {
            AnswerChecker("C");
        }

        private void buttonD_Click(object sender, EventArgs e)
        {
            AnswerChecker("D");
        }
    }
}
