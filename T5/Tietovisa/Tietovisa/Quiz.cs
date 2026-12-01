using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Tietovisa
{
    public partial class Quiz : Form
    {
        string correctAnswer;
        string userAnswer;
        string currentQuestion;
        int currentQuestionIndex = 0;
        Result currentInfo = new();

        public Quiz(QuizInfo quizInfo, int questionCount)
        {
            InitializeComponent();

            QuestionSetter(quizInfo);
        }

        private void QuestionSetter(QuizInfo quizInfo)
        {
            currentInfo = quizInfo.results[currentQuestionIndex];
            currentQuestion = quizInfo.results[currentQuestionIndex].question;
            labelQuestion.Text = currentQuestion;
        }

        private async void AnswerValidation(Result currentInfo)
        {
            await AwaitedValidation(currentInfo);
        }

        private async Task AwaitedValidation(Result currentInfo)
        {
            if (currentInfo.correct_answer == "True")
            {
                correctAnswer = "true";
                if (correctAnswer == userAnswer)
                {
                    labelQuestion.Text = "Correct :)";
                    currentQuestionIndex++;
                    //await Task.Delay(1000);
                    Thread.Sleep(1000);
                    QuestionSetter(currentInfo)
                    labelQuestion.Text = currentQuestion;

                }
                else
                {
                    labelQuestion.Text = "INCORRECT!!";
                    currentQuestionIndex++;
                    //await Task.Delay(1000);
                    Thread.Sleep(1000);
                    labelQuestion.Text = currentQuestion;
                }
            }
            else if (currentInfo.correct_answer == "False")
            {
                correctAnswer = "false";
                if (correctAnswer == userAnswer)
                {
                    labelQuestion.Text = "Correct :)";
                    currentQuestionIndex++;
                    //await Task.Delay(1000);
                    Thread.Sleep(1000);
                    labelQuestion.Text = currentQuestion;
                }
                else
                {
                    labelQuestion.Text = "INCORRECT!!";
                    currentQuestionIndex++;
                    //await Task.Delay(1000);
                    Thread.Sleep(1000);
                    labelQuestion.Text = currentQuestion;
                }
            }
        }

        private void buttonTrue_Click(object sender, EventArgs e)
        {
            userAnswer = "true";
            AnswerValidation(currentInfo);
        }

        private void buttonFalse_Click(object sender, EventArgs e)
        {
            userAnswer = "false";
            AnswerValidation(currentInfo);
        }
    }
}
