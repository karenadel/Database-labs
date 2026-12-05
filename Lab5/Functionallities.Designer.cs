namespace Lab5DB
{
    partial class Functionallities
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
            btnDel = new Button();
            btnAddMatch = new Button();
            btnRanksScore = new Button();
            SuspendLayout();
            // 
            // btnDel
            // 
            btnDel.Location = new Point(154, 58);
            btnDel.Name = "btnDel";
            btnDel.Size = new Size(105, 23);
            btnDel.TabIndex = 0;
            btnDel.Text = "Delete a Player";
            btnDel.UseVisualStyleBackColor = true;
            btnDel.Click += btnDel_Click;
            // 
            // btnAddMatch
            // 
            btnAddMatch.Location = new Point(154, 111);
            btnAddMatch.Name = "btnAddMatch";
            btnAddMatch.Size = new Size(105, 23);
            btnAddMatch.TabIndex = 1;
            btnAddMatch.Text = "Add Match";
            btnAddMatch.UseVisualStyleBackColor = true;
            btnAddMatch.Click += btnAddMatch_Click;
            // 
            // btnRanksScore
            // 
            btnRanksScore.Location = new Point(154, 168);
            btnRanksScore.Name = "btnRanksScore";
            btnRanksScore.Size = new Size(105, 23);
            btnRanksScore.TabIndex = 2;
            btnRanksScore.Text = "Ranks Score";
            btnRanksScore.UseVisualStyleBackColor = true;
            btnRanksScore.Click += this.btnRanksScore_Click;
            // 
            // Functionallities
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(424, 261);
            Controls.Add(btnRanksScore);
            Controls.Add(btnAddMatch);
            Controls.Add(btnDel);
            Name = "Functionallities";
            Text = "Functionallities";
            ResumeLayout(false);
        }

        #endregion

        private Button btnDel;
        private Button btnAddMatch;
        private Button btnRanksScore;
    }
}
