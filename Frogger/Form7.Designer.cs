namespace Frogger
{
    partial class Frogger_Save_Score
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.labUsername = new System.Windows.Forms.Label();
            this.labYourScore = new System.Windows.Forms.Label();
            this.butSubmit = new System.Windows.Forms.Button();
            this.labDone = new System.Windows.Forms.Label();
            this.butPlay = new System.Windows.Forms.Button();
            this.butExit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtUsername
            // 
            this.txtUsername.Location = new System.Drawing.Point(248, 275);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(100, 20);
            this.txtUsername.TabIndex = 0;
            // 
            // labUsername
            // 
            this.labUsername.AutoSize = true;
            this.labUsername.Location = new System.Drawing.Point(271, 248);
            this.labUsername.Name = "labUsername";
            this.labUsername.Size = new System.Drawing.Size(60, 13);
            this.labUsername.TabIndex = 1;
            this.labUsername.Text = "User Name";
            // 
            // labYourScore
            // 
            this.labYourScore.AutoSize = true;
            this.labYourScore.Location = new System.Drawing.Point(268, 354);
            this.labYourScore.Name = "labYourScore";
            this.labYourScore.Size = new System.Drawing.Size(66, 13);
            this.labYourScore.TabIndex = 3;
            this.labYourScore.Text = "Your Score: ";
            // 
            // butSubmit
            // 
            this.butSubmit.Location = new System.Drawing.Point(259, 416);
            this.butSubmit.Name = "butSubmit";
            this.butSubmit.Size = new System.Drawing.Size(75, 23);
            this.butSubmit.TabIndex = 4;
            this.butSubmit.Text = "Submit ";
            this.butSubmit.UseVisualStyleBackColor = true;
            this.butSubmit.Click += new System.EventHandler(this.button1_Click);
            // 
            // labDone
            // 
            this.labDone.AutoSize = true;
            this.labDone.Location = new System.Drawing.Point(281, 479);
            this.labDone.Name = "labDone";
            this.labDone.Size = new System.Drawing.Size(33, 13);
            this.labDone.TabIndex = 5;
            this.labDone.Text = "Done";
            this.labDone.Visible = false;
            // 
            // butPlay
            // 
            this.butPlay.Location = new System.Drawing.Point(259, 530);
            this.butPlay.Name = "butPlay";
            this.butPlay.Size = new System.Drawing.Size(75, 23);
            this.butPlay.TabIndex = 6;
            this.butPlay.Text = "Play";
            this.butPlay.UseVisualStyleBackColor = true;
            this.butPlay.Click += new System.EventHandler(this.butPlay_Click);
            // 
            // butExit
            // 
            this.butExit.Location = new System.Drawing.Point(259, 577);
            this.butExit.Name = "butExit";
            this.butExit.Size = new System.Drawing.Size(75, 23);
            this.butExit.TabIndex = 7;
            this.butExit.Text = "Exit";
            this.butExit.UseVisualStyleBackColor = true;
            this.butExit.Click += new System.EventHandler(this.butExit_Click);
            // 
            // Frogger_Save_Score
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 761);
            this.Controls.Add(this.butExit);
            this.Controls.Add(this.butPlay);
            this.Controls.Add(this.labDone);
            this.Controls.Add(this.butSubmit);
            this.Controls.Add(this.labYourScore);
            this.Controls.Add(this.labUsername);
            this.Controls.Add(this.txtUsername);
            this.Name = "Frogger_Save_Score";
            this.Text = "Form7";
            this.Load += new System.EventHandler(this.Frogger_Save_Score_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label labUsername;
        private System.Windows.Forms.Label labYourScore;
        private System.Windows.Forms.Button butSubmit;
        private System.Windows.Forms.Label labDone;
        private System.Windows.Forms.Button butPlay;
        private System.Windows.Forms.Button butExit;
    }
}