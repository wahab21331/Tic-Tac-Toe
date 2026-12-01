using Cours14_XO_Game.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Cours14_XO_Game
{

    public partial class fGame : Form
    {

        enum enPlayerTurn { ePlayer1, ePlayer2 }
         enum eWinner { eWinnerPlayer1, eWinnerPlayer2, eDraw,eInProgress}
         struct sGameStatus
        {
            public byte PlayCount;
            public eWinner Winner;
            public bool GameOver;

        }
        sGameStatus GameStatu;
        enPlayerTurn Player;
        public fGame()
        {
            InitializeComponent();
           
            pbQ1.Parent = pictureBox1;
            pbQ2.Parent = pictureBox1;
            pbQ3.Parent = pictureBox1;
            pbQ4.Parent = pictureBox1;
            pbQ5.Parent = pictureBox1;
            pbQ6.Parent = pictureBox1;
            pbQ7.Parent = pictureBox1;
            pbQ8.Parent = pictureBox1;
            pbQ9.Parent = pictureBox1;
            lPlayerTurn.Parent = pictureBox1;
            lTurn.Parent = pictureBox1;
            lWinner.Parent = pictureBox1;
            lWinnerPlayer.Parent = pictureBox1;
            RestartGame();


        }

        private void Pain(object sender, PaintEventArgs e)
        {
            Color White = Color.FromArgb(255, 255, 255, 255);
            Pen Pen = new Pen(White);
            Pen.Width = 10;
            Pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
            Pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;
            e.Graphics.DrawLine(Pen, 700, 50, 700, 425);
            e.Graphics.DrawLine(Pen, 825, 50, 825, 425);
            e.Graphics.DrawLine(Pen, 575, 175, 950, 175);
            e.Graphics.DrawLine(Pen, 575, 300, 950, 300);
        }

        void ChnageImage(PictureBox Btn)
        {
            if(GameStatu.GameOver)
            {
                return;
            }
            
            if (Btn.Tag.ToString() == "Hidden")
            {
                switch (Player)
                {
                    case enPlayerTurn.ePlayer2:
                        Btn.Image = Resources.حلقة_زرقاء_مرسومة_بفرشاة;
                        lPlayerTurn.Text = "Player1";
                        Player = enPlayerTurn.ePlayer1;
                        GameStatu.PlayCount++;
                        Btn.Tag = "O";
                        VerfierWinner();
                        break;
                    case enPlayerTurn.ePlayer1:
                        Btn.Image = Resources.images_removebg_preview;
                        lPlayerTurn.Text = "Player2";
                        Player = enPlayerTurn.ePlayer2;
                        GameStatu.PlayCount++;
                        Btn.Tag = "X";
                        VerfierWinner();
                        break;

                }
                if (GameStatu.PlayCount == 9 && !GameStatu.GameOver)
                {
                    GameStatu.GameOver = true;
                    GameStatu.Winner = eWinner.eDraw;
                    EndGame();
                }
            }
            else
            {
                MessageBox.Show("Wrong choise", "Wrong", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }
        bool CheckValue(PictureBox Btn1, PictureBox Btn2, PictureBox Btn3)
        {
            if ((Btn1.Tag.ToString() != "Hidden") && Btn1.Tag == Btn2.Tag && Btn3.Tag == Btn1.Tag) 
            {
                Btn1.BackColor = Color.GreenYellow;
                Btn2.BackColor = Color.GreenYellow;
                Btn3.BackColor = Color.GreenYellow;
                if (Btn1.Tag.ToString() == "O")
                {
                    GameStatu.Winner = eWinner.eWinnerPlayer1;
                    GameStatu.GameOver = true;
                    EndGame();
                    return true;
                }
                else
                {
                    GameStatu.Winner = eWinner.eWinnerPlayer2;
                    GameStatu.GameOver = true;
                    EndGame();
                    return true;
                }
            }
           
            return false;
        }
        void VerfierWinner()
        {

            if (CheckValue(pbQ1, pbQ2, pbQ3))
                return;

            if (CheckValue(pbQ1, pbQ4, pbQ7))
                return;

            if (CheckValue(pbQ1, pbQ5, pbQ9))
                return;
            if (CheckValue(pbQ2, pbQ5, pbQ8))
                return;
            if (CheckValue(pbQ3, pbQ6, pbQ9))
                return;
            if (CheckValue(pbQ4, pbQ5, pbQ6))
                return;
            if (CheckValue(pbQ7, pbQ8, pbQ9))
                return;
            if (CheckValue(pbQ3, pbQ5, pbQ7))
                return;

        }
        void EndGame()
        {
            lPlayerTurn.Text = "Game Over";
            switch (GameStatu.Winner)
            {
                case eWinner.eWinnerPlayer1:
                    lWinnerPlayer.Text = "Player1";
                    break;
                case eWinner.eWinnerPlayer2:
                    lWinnerPlayer.Text = "Player2";
                    break;
                default:
                    lWinnerPlayer.Text = "Draw";
                    break;
            }
            MessageBox.Show("Game Over", "GameOver", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void pbQ_Click(object sender, EventArgs e)
        {
            ChnageImage((PictureBox)sender);
        }
       
        void ResetPictureBoxe(PictureBox Btn)
        {
            Btn.Tag = "Hidden";
            Btn.BackColor = Color.Transparent;
            Btn.Image = Resources.Question;
        }
        void RestartGame()
        {
            ResetPictureBoxe(pbQ1);
            ResetPictureBoxe(pbQ2);
            ResetPictureBoxe(pbQ3);
            ResetPictureBoxe(pbQ4);
            ResetPictureBoxe(pbQ5);
            ResetPictureBoxe(pbQ6);
            ResetPictureBoxe(pbQ7);
            ResetPictureBoxe(pbQ8);
            ResetPictureBoxe(pbQ9);
            Player = enPlayerTurn.ePlayer1;
            lPlayerTurn.Text = "Player1";
            GameStatu.PlayCount = 0;
            GameStatu.GameOver=false;
            GameStatu.Winner=eWinner.eInProgress;
            lWinnerPlayer.Text = "In Progress";
           
           
        }
        private void bResartGame_Click(object sender, EventArgs e)
        {
           RestartGame();
        }

       
    }
}

