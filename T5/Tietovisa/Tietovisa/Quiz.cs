
namespace Tietovisa
{
    public partial class Quiz : Form
    {
        readonly string correctDisplay = "Correct! :)";
        readonly string incorrectDisplay = "Incorrect.. :/";
        string correctAnswer;
        string userAnswer;
        string currentQuestion;
        int currentQuestionIndex = 0;
        int points = 0;
        int totalPossibleScore;
        QuizInfo quizInfo;
        Result currentInfo = new();
        List<string> allAnswerOptions;
        Button button1 = new();
        Button button2 = new();
        Button button3 = new();
        Button button4 = new();

        public Quiz(QuizInfo quizInfo, int questionCount)
        {
            InitializeComponent();

            InitialQuestionSetter(quizInfo);
            ButtonSetter(quizInfo);
            totalPossibleScore = questionCount;
        }

        private void ButtonSetter(QuizInfo quizInfo)
        {
            if (currentInfo.type == "boolean")
            {

                button1.Location = new Point(100, 300);
                button2.Location = new Point(600, 300);

                button1.Text = allAnswerOptions[0];
                button2.Text = allAnswerOptions[1];

                button1.Size = new Size(100, 50);
                button2.Size = new Size(100, 50);

                this.Controls.Add(button1);
                this.Controls.Add(button2);

                button1.Click += button_Click;
                button2.Click += button_Click;
            }
            else
            {
                button1.Location = new Point(100, 300);
                button2.Location = new Point(600, 300);
                button3.Location = new Point(100, 420);
                button4.Location = new Point(600, 420);

                button1.Text = allAnswerOptions[0];
                button2.Text = allAnswerOptions[1];
                button3.Text = allAnswerOptions[2];
                button4.Text = allAnswerOptions[3];

                button1.Size = new Size(100, 50);
                button2.Size = new Size(100, 50);
                button3.Size = new Size(100, 50);
                button4.Size = new Size(100, 50);

                this.Controls.Add(button1);
                this.Controls.Add(button2);
                this.Controls.Add(button3);
                this.Controls.Add(button4);

                button1.Click += button_Click;
                button2.Click += button_Click;
                button3.Click += button_Click;
                button4.Click += button_Click;

            }
        }

        private void InitialQuestionSetter(QuizInfo quizInfos)
        {
            quizInfo = quizInfos;
            currentInfo = quizInfo.results[currentQuestionIndex];
            currentQuestion = currentInfo.question;
            allAnswerOptions = currentInfo.incorrect_answers.ToList<string>();
            allAnswerOptions.Add(currentInfo.correct_answer);
            labelQuestion.Text = currentQuestion;
        }

        private async void AnswerValidation()
        {
            await AwaitedValidation();
        }

        private async Task AwaitedValidation()
        {
            correctAnswer = currentInfo.correct_answer;

            if (correctAnswer == userAnswer) // correct answer
            {
                labelQuestion.Text = correctDisplay;
                PointCounter();
                await ShowNextQuestion();
            }
            else // incorrect answer
            {
                labelQuestion.Text = incorrectDisplay;
                PointCounter();
                await ShowNextQuestion();
            }
        }

        private async Task ShowNextQuestion()
        {
            ButtonFreeze();
            await Task.Delay(1000);
            ButtonUnFreeze();

            if (currentQuestionIndex == quizInfo.results.Count() - 1)
            {
                this.Close();

                if (points == totalPossibleScore)
                {
                    MessageBox.Show($"Your total score was {points} out of {totalPossibleScore}. Very nice! :)");
                }
                else MessageBox.Show($"Your total score was {points} out of {totalPossibleScore}");

                return;
            }

            currentQuestionIndex++;

            currentInfo = quizInfo.results[currentQuestionIndex];

            ButtonAnswerSetter();

            currentQuestion = currentInfo.question;
            labelQuestion.Text = currentQuestion;
            return;
        }

        private void button_Click(object sender, EventArgs e)
        {
            var button = (Button)sender;
            userAnswer = button.Text;
            AnswerValidation();
        }

        private void ButtonFreeze()
        {
            button1.Enabled = false;
            button2.Enabled = false;
            button3.Enabled = false;
            button4.Enabled = false;
        }

        private void ButtonUnFreeze()
        {
            button1.Enabled = true;
            button2.Enabled = true;
            button3.Enabled = true;
            button4.Enabled = true;
        }
        private void ButtonAnswerSetter()
        {
            allAnswerOptions = currentInfo.incorrect_answers.ToList<string>();
            allAnswerOptions.Add(currentInfo.correct_answer);

            if (currentInfo.type == "boolean")
            {
                button1.Text = allAnswerOptions[0];
                button2.Text = allAnswerOptions[1];
            }
            else
            {
                button1.Text = allAnswerOptions[0];
                button2.Text = allAnswerOptions[1];
                button3.Text = allAnswerOptions[2];
                button4.Text = allAnswerOptions[3];
            }
        }
        public void PointCounter()
        {
            if (labelQuestion.Text == correctDisplay)
            {
                points++;
            }
            labelPoints.Text = "Points: " + points + "/" + totalPossibleScore;
        }
        public async Task CountdownTimer()
        {
            int i = 30;

            while (i > 30)
            {
                labelTimeLeft.Text = "Time left: " + i.ToString();
                Thread.Sleep(1000);
                i--;
            }
            await ShowNextQuestion();
        }
    }
}
