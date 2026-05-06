namespace ShotGun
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
            buttonShoot = new Button();
            buttonLoad = new Button();
            buttonBlock = new Button();
            buttonShotGun = new Button();
            buttonRestart = new Button();
            labelPlayerShot = new Label();
            labelComputerShot = new Label();
            labelStatus = new Label();
            SuspendLayout();
            // 
            // buttonShoot
            // 
            buttonShoot.Location = new Point(12, 257);
            buttonShoot.Name = "buttonShoot";
            buttonShoot.Size = new Size(112, 34);
            buttonShoot.TabIndex = 0;
            buttonShoot.Text = "Shoot";
            buttonShoot.UseVisualStyleBackColor = true;
            buttonShoot.Click += buttonShoot_Click;
            // 
            // buttonLoad
            // 
            buttonLoad.Location = new Point(252, 257);
            buttonLoad.Name = "buttonLoad";
            buttonLoad.Size = new Size(112, 34);
            buttonLoad.TabIndex = 1;
            buttonLoad.Text = "Load";
            buttonLoad.UseVisualStyleBackColor = true;
            buttonLoad.Click += buttonLoad_Click;
            // 
            // buttonBlock
            // 
            buttonBlock.Location = new Point(495, 257);
            buttonBlock.Name = "buttonBlock";
            buttonBlock.Size = new Size(112, 34);
            buttonBlock.TabIndex = 2;
            buttonBlock.Text = "Block";
            buttonBlock.UseVisualStyleBackColor = true;
            buttonBlock.Click += buttonBlock_Click;
            // 
            // buttonShotGun
            // 
            buttonShotGun.Location = new Point(737, 257);
            buttonShotGun.Name = "buttonShotGun";
            buttonShotGun.Size = new Size(112, 34);
            buttonShotGun.TabIndex = 3;
            buttonShotGun.Text = "ShotGun";
            buttonShotGun.UseVisualStyleBackColor = true;
            buttonShotGun.Click += buttonShotGun_Click;
            // 
            // buttonRestart
            // 
            buttonRestart.Location = new Point(350, 445);
            buttonRestart.Name = "buttonRestart";
            buttonRestart.Size = new Size(151, 34);
            buttonRestart.TabIndex = 4;
            buttonRestart.Text = "RestartGame";
            buttonRestart.UseVisualStyleBackColor = true;
            buttonRestart.Click += buttonRestart_Click;
            // 
            // labelPlayerShot
            // 
            labelPlayerShot.AutoSize = true;
            labelPlayerShot.Location = new Point(106, 88);
            labelPlayerShot.Name = "labelPlayerShot";
            labelPlayerShot.Size = new Size(96, 25);
            labelPlayerShot.TabIndex = 5;
            labelPlayerShot.Text = "PlayerShot";
            // 
            // labelComputerShot
            // 
            labelComputerShot.AutoSize = true;
            labelComputerShot.Location = new Point(106, 156);
            labelComputerShot.Name = "labelComputerShot";
            labelComputerShot.Size = new Size(129, 25);
            labelComputerShot.TabIndex = 6;
            labelComputerShot.Text = "ComputerShot";
            // 
            // labelStatus
            // 
            labelStatus.AutoSize = true;
            labelStatus.Location = new Point(106, 350);
            labelStatus.Name = "labelStatus";
            labelStatus.Size = new Size(60, 25);
            labelStatus.TabIndex = 7;
            labelStatus.Text = "Status";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(926, 558);
            Controls.Add(labelStatus);
            Controls.Add(labelComputerShot);
            Controls.Add(labelPlayerShot);
            Controls.Add(buttonRestart);
            Controls.Add(buttonShotGun);
            Controls.Add(buttonBlock);
            Controls.Add(buttonLoad);
            Controls.Add(buttonShoot);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonShoot;
        private Button buttonLoad;
        private Button buttonBlock;
        private Button buttonShotGun;
        private Button buttonRestart;
        private Label labelPlayerShot;
        private Label labelComputerShot;
        private Label labelStatus;
    }
}
