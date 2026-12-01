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
        const string correct = "correct";
        const string incorrect = "incorrect";
        string correctAnswer;
        string userAnswer;
        string currentQuestion;
        int currentQuestionIndex = 0;
        Result currentInfo = new();

        public Quiz(QuizInfo quizInfo, int questionCount)
        {
            InitializeComponent();

            userAnswer = "none";

                    currentInfo = quizInfo.results[currentQuestionIndex];
                    string currentQuestion = quizInfo.results[currentQuestionIndex].question;
                    labelQuestion.Text = currentQuestion;

                    //AnswerValidation(currentInfo, sustain);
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
                        await Task.Delay(1000);
                        labelQuestion.Text = currentQuestion;

                    }   
                    else
                    {
                        labelQuestion.Text = "INCORRECT!!";
                        currentQuestionIndex++;
                        await Task.Delay(1000);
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
                        await Task.Delay(1000);
                        labelQuestion.Text = currentQuestion;
                    }
                    else
                    {
                        labelQuestion.Text = "INCORRECT!!";
                        currentQuestionIndex++;
                        await Task.Delay(1000);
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
