using Org.BouncyCastle.Asn1.X509;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using MySqlX.XDevAPI;

namespace Frogger
{
    public partial class Frogger_Save_Score : Form
    {

        string next = "leave";
        public Frogger_Save_Score()
        {
            InitializeComponent();
            labYourScore.Text = "Your Score: " + Program.score;
        }

        public static MySqlConnection connection = new MySqlConnection("Server=172.16.100.88;Database=sweshahy;Uid=sweshahy;Pwd=pass");
        public static object doRQuery(string command, int i)
        {
            connection.Close();
            connection.Open();
            MySqlCommand query = connection.CreateCommand();
            query.CommandText = command;
            MySqlDataReader reader = query.ExecuteReader();
            reader.Read();
            return reader.GetValue(i);
        }
        public static void doWQuery(string command)
        {
            connection.Close();
            connection.Open();
            var cmd = new MySqlCommand();
            cmd.Connection = connection;
            cmd.CommandText = command;
            cmd.ExecuteNonQuery();
        }
        DataTable table = new DataTable();

        public string getNext()
        {
            return next;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int highestuID = 0;
            for (int i = 0; i <= int.Parse(doRQuery("SELECT COUNT(*) FROM Leaderboard",0).ToString()); i++)
            {
                if (highestuID < i) highestuID = i;
            }
            
            doWQuery($"INSERT INTO Leaderboard (PersonID, Username, score) VALUES ({highestuID+1},\"{txtUsername.Text}\",{Program.score})");
            labDone.Visible = true;
        }

        private void Frogger_Save_Score_Load(object sender, EventArgs e)
        {

        }

        private void butPlay_Click(object sender, EventArgs e)
        {
            next = "MainMenu";
            Close();
        }

        private void butExit_Click(object sender, EventArgs e)
        {
            next = "Leave";
            Close();
        }
    }
}
