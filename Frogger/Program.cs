using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Frogger
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        public static int score;
        [STAThread]
        static void Main()
        {
            
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            string next = "MainMenu";
            GameMenu gameMenu;
            Form3 gameOverMenu;
            Win winMenu;
            MainMenu mainMenu;
            Frogger_Leaderboard leaderboard;
            skinSelect skinSelect;
            Frogger_Save_Score frogger_Save_Score;
            while (next != "Leave")
            {
                switch (next)
                {
                    case "Game":
                        gameMenu = new GameMenu();
                        Application.Run(gameMenu);
                        next = gameMenu.getNext();
                        break;
                    case "GameOverMenu":
                        gameOverMenu = new Form3();
                        Application.Run(gameOverMenu);
                        next = gameOverMenu.getNext();
                        break;
                    case "WinMenu":
                        winMenu = new Win();
                        Application.Run(winMenu);
                        next = winMenu.getNext();
                        break;
                    case "MainMenu":
                        mainMenu = new MainMenu();
                        Application.Run(mainMenu);
                        next = mainMenu.getNext();
                        break;
                    case "SkinSelectMenu":
                        skinSelect = new skinSelect();
                        Application.Run(skinSelect);
                        next = skinSelect.getNext();
                        break;
                    case "leaderboard":
                        leaderboard = new Frogger_Leaderboard();
                        Application.Run(leaderboard);
                        next = leaderboard.getNext();
                        break;
                    case "saveScore":
                        frogger_Save_Score = new Frogger_Save_Score();
                        Application.Run(frogger_Save_Score);
                        next = frogger_Save_Score.getNext();
                        break;



                }
            }

        }
    }
}
