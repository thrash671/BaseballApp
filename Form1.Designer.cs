namespace BaseballApp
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            picBall = new PictureBox();
            lblRidge = new Label();
            lblCooper = new Label();
            lblLangston = new Label();
            lblBrody = new Label();
            lblRhylin = new Label();
            lblWalker = new Label();
            lblBrady = new Label();
            lblAce = new Label();
            lblHudson = new Label();
            lblWarren = new Label();
            lblHayes = new Label();
            lblRunner1 = new Label();
            lblRunner2 = new Label();
            lblRunner3 = new Label();
            lblRunner4 = new Label();
            btnResetPlayers = new Button();
            btnResetRunners = new Button();
            ((System.ComponentModel.ISupportInitialize)picBall).BeginInit();
            SuspendLayout();
            // 
            // picBall
            // 
            picBall.BackgroundImage = (Image)resources.GetObject("picBall.BackgroundImage");
            picBall.BackgroundImageLayout = ImageLayout.Stretch;
            picBall.Location = new Point(606, 611);
            picBall.Name = "picBall";
            picBall.Size = new Size(28, 33);
            picBall.TabIndex = 12;
            picBall.TabStop = false;
            picBall.MouseDown += pictureBox1_MouseDown;
            picBall.MouseMove += pictureBox1_MouseMove;
            picBall.MouseUp += pictureBox1_MouseUp;
            // 
            // lblRidge
            // 
            lblRidge.BackColor = SystemColors.ActiveCaptionText;
            lblRidge.BorderStyle = BorderStyle.Fixed3D;
            lblRidge.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRidge.ForeColor = SystemColors.ButtonHighlight;
            lblRidge.Location = new Point(314, 219);
            lblRidge.Name = "lblRidge";
            lblRidge.Size = new Size(69, 23);
            lblRidge.TabIndex = 20;
            lblRidge.Text = "Ridge";
            lblRidge.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblCooper
            // 
            lblCooper.BackColor = SystemColors.ActiveCaptionText;
            lblCooper.BorderStyle = BorderStyle.Fixed3D;
            lblCooper.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCooper.ForeColor = SystemColors.ButtonHighlight;
            lblCooper.Location = new Point(487, 149);
            lblCooper.Name = "lblCooper";
            lblCooper.Size = new Size(69, 23);
            lblCooper.TabIndex = 21;
            lblCooper.Text = "Cooper";
            lblCooper.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblLangston
            // 
            lblLangston.BackColor = SystemColors.ActiveCaptionText;
            lblLangston.BorderStyle = BorderStyle.Fixed3D;
            lblLangston.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLangston.ForeColor = SystemColors.ButtonHighlight;
            lblLangston.Location = new Point(709, 149);
            lblLangston.Name = "lblLangston";
            lblLangston.Size = new Size(69, 23);
            lblLangston.TabIndex = 22;
            lblLangston.Text = "Langston";
            lblLangston.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblBrody
            // 
            lblBrody.BackColor = SystemColors.ActiveCaptionText;
            lblBrody.BorderStyle = BorderStyle.Fixed3D;
            lblBrody.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBrody.ForeColor = SystemColors.ButtonHighlight;
            lblBrody.Location = new Point(919, 219);
            lblBrody.Name = "lblBrody";
            lblBrody.Size = new Size(69, 23);
            lblBrody.TabIndex = 23;
            lblBrody.Text = "Brody";
            lblBrody.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblRhylin
            // 
            lblRhylin.BackColor = SystemColors.ActiveCaptionText;
            lblRhylin.BorderStyle = BorderStyle.Fixed3D;
            lblRhylin.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRhylin.ForeColor = SystemColors.ButtonHighlight;
            lblRhylin.Location = new Point(787, 430);
            lblRhylin.Name = "lblRhylin";
            lblRhylin.Size = new Size(69, 23);
            lblRhylin.TabIndex = 24;
            lblRhylin.Text = "Rhylin";
            lblRhylin.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblWalker
            // 
            lblWalker.BackColor = SystemColors.ActiveCaptionText;
            lblWalker.BorderStyle = BorderStyle.Fixed3D;
            lblWalker.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblWalker.ForeColor = SystemColors.ButtonHighlight;
            lblWalker.Location = new Point(726, 302);
            lblWalker.Name = "lblWalker";
            lblWalker.Size = new Size(69, 23);
            lblWalker.TabIndex = 25;
            lblWalker.Text = "Walker";
            lblWalker.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblBrady
            // 
            lblBrady.BackColor = SystemColors.ActiveCaptionText;
            lblBrady.BorderStyle = BorderStyle.Fixed3D;
            lblBrady.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBrady.ForeColor = SystemColors.ButtonHighlight;
            lblBrady.Location = new Point(474, 302);
            lblBrady.Name = "lblBrady";
            lblBrady.Size = new Size(69, 23);
            lblBrady.TabIndex = 26;
            lblBrady.Text = "Brady";
            lblBrady.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblAce
            // 
            lblAce.BackColor = SystemColors.ActiveCaptionText;
            lblAce.BorderStyle = BorderStyle.Fixed3D;
            lblAce.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAce.ForeColor = SystemColors.ButtonHighlight;
            lblAce.Location = new Point(393, 430);
            lblAce.Name = "lblAce";
            lblAce.Size = new Size(69, 23);
            lblAce.TabIndex = 27;
            lblAce.Text = "Ace";
            lblAce.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblHudson
            // 
            lblHudson.BackColor = SystemColors.ActiveCaptionText;
            lblHudson.BorderStyle = BorderStyle.Fixed3D;
            lblHudson.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHudson.ForeColor = SystemColors.ButtonHighlight;
            lblHudson.Location = new Point(587, 482);
            lblHudson.Name = "lblHudson";
            lblHudson.Size = new Size(69, 23);
            lblHudson.TabIndex = 28;
            lblHudson.Text = "Hudson";
            lblHudson.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblWarren
            // 
            lblWarren.BackColor = SystemColors.ActiveCaptionText;
            lblWarren.BorderStyle = BorderStyle.Fixed3D;
            lblWarren.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblWarren.ForeColor = SystemColors.ButtonHighlight;
            lblWarren.Location = new Point(587, 710);
            lblWarren.Name = "lblWarren";
            lblWarren.Size = new Size(69, 23);
            lblWarren.TabIndex = 29;
            lblWarren.Text = "Warren";
            lblWarren.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblHayes
            // 
            lblHayes.BackColor = SystemColors.ActiveCaptionText;
            lblHayes.BorderStyle = BorderStyle.Fixed3D;
            lblHayes.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHayes.ForeColor = SystemColors.ButtonHighlight;
            lblHayes.Location = new Point(157, 730);
            lblHayes.Name = "lblHayes";
            lblHayes.Size = new Size(69, 23);
            lblHayes.TabIndex = 30;
            lblHayes.Text = "Hayes";
            lblHayes.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblRunner1
            // 
            lblRunner1.BackColor = Color.Red;
            lblRunner1.BorderStyle = BorderStyle.Fixed3D;
            lblRunner1.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRunner1.ForeColor = Color.Red;
            lblRunner1.Location = new Point(1028, 596);
            lblRunner1.Name = "lblRunner1";
            lblRunner1.Size = new Size(69, 23);
            lblRunner1.TabIndex = 31;
            lblRunner1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblRunner2
            // 
            lblRunner2.BackColor = Color.Red;
            lblRunner2.BorderStyle = BorderStyle.Fixed3D;
            lblRunner2.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRunner2.ForeColor = Color.Red;
            lblRunner2.Location = new Point(1028, 649);
            lblRunner2.Name = "lblRunner2";
            lblRunner2.Size = new Size(69, 23);
            lblRunner2.TabIndex = 32;
            lblRunner2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblRunner3
            // 
            lblRunner3.BackColor = Color.Red;
            lblRunner3.BorderStyle = BorderStyle.Fixed3D;
            lblRunner3.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRunner3.ForeColor = Color.Red;
            lblRunner3.Location = new Point(1028, 699);
            lblRunner3.Name = "lblRunner3";
            lblRunner3.Size = new Size(69, 23);
            lblRunner3.TabIndex = 33;
            lblRunner3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblRunner4
            // 
            lblRunner4.BackColor = Color.Red;
            lblRunner4.BorderStyle = BorderStyle.Fixed3D;
            lblRunner4.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRunner4.ForeColor = Color.Red;
            lblRunner4.Location = new Point(1028, 747);
            lblRunner4.Name = "lblRunner4";
            lblRunner4.Size = new Size(69, 23);
            lblRunner4.TabIndex = 34;
            lblRunner4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnResetPlayers
            // 
            btnResetPlayers.Location = new Point(139, 543);
            btnResetPlayers.Name = "btnResetPlayers";
            btnResetPlayers.Size = new Size(99, 23);
            btnResetPlayers.TabIndex = 35;
            btnResetPlayers.Text = "Reset Players";
            btnResetPlayers.UseVisualStyleBackColor = true;
            btnResetPlayers.Click += btnResetPlayers_Click;
            // 
            // btnResetRunners
            // 
            btnResetRunners.Location = new Point(139, 583);
            btnResetRunners.Name = "btnResetRunners";
            btnResetRunners.Size = new Size(99, 23);
            btnResetRunners.TabIndex = 36;
            btnResetRunners.Text = "Reset Runners";
            btnResetRunners.UseVisualStyleBackColor = true;
            btnResetRunners.Click += btnResetRunners_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Zoom;
            ClientSize = new Size(1259, 849);
            Controls.Add(btnResetRunners);
            Controls.Add(btnResetPlayers);
            Controls.Add(lblRunner4);
            Controls.Add(lblRunner3);
            Controls.Add(lblRunner2);
            Controls.Add(lblRunner1);
            Controls.Add(lblHayes);
            Controls.Add(lblWarren);
            Controls.Add(lblHudson);
            Controls.Add(lblAce);
            Controls.Add(lblBrady);
            Controls.Add(lblWalker);
            Controls.Add(lblRhylin);
            Controls.Add(lblBrody);
            Controls.Add(lblLangston);
            Controls.Add(lblCooper);
            Controls.Add(lblRidge);
            Controls.Add(picBall);
            Name = "Form1";
            Text = "Baseball";
            ((System.ComponentModel.ISupportInitialize)picBall).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private PictureBox picBall;
        private Label lblRidge;
        private Label lblCooper;
        private Label lblLangston;
        private Label lblBrody;
        private Label lblRhylin;
        private Label lblWalker;
        private Label lblBrady;
        private Label lblAce;
        private Label lblHudson;
        private Label lblWarren;
        private Label lblHayes;
        private Label lblRunner1;
        private Label lblRunner2;
        private Label lblRunner3;
        private Label lblRunner4;
        private Button btnResetPlayers;
        private Button btnResetRunners;
    }
}
