namespace QuizApp
{
    partial class Form1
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
            components = new System.ComponentModel.Container();
            panelNorth = new Panel();
            labelQuestion = new Label();
            panelSouth = new Panel();
            labelAnswer = new Label();
            panelWest = new Panel();
            panelEast = new Panel();
            panelCenter = new Panel();
            buttonD = new Button();
            buttonC = new Button();
            buttonB = new Button();
            buttonA = new Button();
            timer1 = new System.Windows.Forms.Timer(components);
            panelNorth.SuspendLayout();
            panelSouth.SuspendLayout();
            panelCenter.SuspendLayout();
            SuspendLayout();
            // 
            // panelNorth
            // 
            panelNorth.Controls.Add(labelQuestion);
            panelNorth.Dock = DockStyle.Top;
            panelNorth.Location = new Point(0, 0);
            panelNorth.Name = "panelNorth";
            panelNorth.Size = new Size(800, 67);
            panelNorth.TabIndex = 0;
            // 
            // labelQuestion
            // 
            labelQuestion.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            labelQuestion.Location = new Point(115, 23);
            labelQuestion.Name = "labelQuestion";
            labelQuestion.Size = new Size(570, 25);
            labelQuestion.TabIndex = 0;
            labelQuestion.Text = "Question";
            labelQuestion.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelSouth
            // 
            panelSouth.Controls.Add(labelAnswer);
            panelSouth.Dock = DockStyle.Bottom;
            panelSouth.Location = new Point(0, 389);
            panelSouth.Name = "panelSouth";
            panelSouth.Size = new Size(800, 61);
            panelSouth.TabIndex = 1;
            // 
            // labelAnswer
            // 
            labelAnswer.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            labelAnswer.Location = new Point(115, 16);
            labelAnswer.Name = "labelAnswer";
            labelAnswer.Size = new Size(570, 25);
            labelAnswer.TabIndex = 1;
            labelAnswer.Text = "Answer";
            labelAnswer.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelWest
            // 
            panelWest.Dock = DockStyle.Left;
            panelWest.Location = new Point(0, 67);
            panelWest.Name = "panelWest";
            panelWest.Size = new Size(115, 322);
            panelWest.TabIndex = 2;
            // 
            // panelEast
            // 
            panelEast.Dock = DockStyle.Right;
            panelEast.Location = new Point(685, 67);
            panelEast.Name = "panelEast";
            panelEast.Size = new Size(115, 322);
            panelEast.TabIndex = 3;
            // 
            // panelCenter
            // 
            panelCenter.Controls.Add(buttonD);
            panelCenter.Controls.Add(buttonC);
            panelCenter.Controls.Add(buttonB);
            panelCenter.Controls.Add(buttonA);
            panelCenter.Dock = DockStyle.Fill;
            panelCenter.Location = new Point(115, 67);
            panelCenter.Name = "panelCenter";
            panelCenter.Size = new Size(570, 322);
            panelCenter.TabIndex = 4;
            // 
            // buttonD
            // 
            buttonD.Location = new Point(293, 172);
            buttonD.Name = "buttonD";
            buttonD.Size = new Size(277, 150);
            buttonD.TabIndex = 3;
            buttonD.Text = "D";
            buttonD.UseVisualStyleBackColor = true;
            buttonD.Click += buttonD_Click;
            // 
            // buttonC
            // 
            buttonC.Location = new Point(0, 172);
            buttonC.Name = "buttonC";
            buttonC.Size = new Size(277, 150);
            buttonC.TabIndex = 2;
            buttonC.Text = "C";
            buttonC.UseVisualStyleBackColor = true;
            buttonC.Click += buttonC_Click;
            // 
            // buttonB
            // 
            buttonB.Location = new Point(293, 0);
            buttonB.Name = "buttonB";
            buttonB.Size = new Size(277, 150);
            buttonB.TabIndex = 1;
            buttonB.Text = "B";
            buttonB.UseVisualStyleBackColor = true;
            buttonB.Click += buttonB_Click;
            // 
            // buttonA
            // 
            buttonA.Location = new Point(0, 0);
            buttonA.Name = "buttonA";
            buttonA.Size = new Size(277, 150);
            buttonA.TabIndex = 0;
            buttonA.Text = "A";
            buttonA.UseVisualStyleBackColor = true;
            buttonA.Click += buttonA_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panelCenter);
            Controls.Add(panelEast);
            Controls.Add(panelWest);
            Controls.Add(panelSouth);
            Controls.Add(panelNorth);
            Name = "Form1";
            Text = "QuizApp by Aditya";
            panelNorth.ResumeLayout(false);
            panelSouth.ResumeLayout(false);
            panelCenter.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelNorth;
        private Panel panelSouth;
        private Panel panelWest;
        private Panel panelEast;
        private Panel panelCenter;
        private Label labelQuestion;
        private Label labelAnswer;
        private Button buttonD;
        private Button buttonC;
        private Button buttonB;
        private Button buttonA;
        private System.Windows.Forms.Timer timer1;
    }
}
