namespace Tutorial
{
    partial class Form1
    {
        /// <summary>
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 디자이너에서 생성한 코드

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            this.tutorialIcon_UC3 = new Tutorial.TutorialIcon_UC();
            this.tutorialIcon_UC2 = new Tutorial.TutorialIcon_UC();
            this.tutorialIcon_UC1 = new Tutorial.TutorialIcon_UC();
            this.SuspendLayout();
            // 
            // tutorialIcon_UC3
            // 
            this.tutorialIcon_UC3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.tutorialIcon_UC3.Location = new System.Drawing.Point(1072, 9);
            this.tutorialIcon_UC3.Margin = new System.Windows.Forms.Padding(0);
            this.tutorialIcon_UC3.Name = "tutorialIcon_UC3";
            this.tutorialIcon_UC3.Padding = new System.Windows.Forms.Padding(7);
            this.tutorialIcon_UC3.Size = new System.Drawing.Size(37, 37);
            this.tutorialIcon_UC3.TabIndex = 5;
            // 
            // tutorialIcon_UC2
            // 
            this.tutorialIcon_UC2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.tutorialIcon_UC2.Location = new System.Drawing.Point(709, 251);
            this.tutorialIcon_UC2.Margin = new System.Windows.Forms.Padding(0);
            this.tutorialIcon_UC2.Name = "tutorialIcon_UC2";
            this.tutorialIcon_UC2.Padding = new System.Windows.Forms.Padding(7);
            this.tutorialIcon_UC2.Size = new System.Drawing.Size(37, 37);
            this.tutorialIcon_UC2.TabIndex = 3;
            // 
            // tutorialIcon_UC1
            // 
            this.tutorialIcon_UC1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.tutorialIcon_UC1.Location = new System.Drawing.Point(249, 417);
            this.tutorialIcon_UC1.Margin = new System.Windows.Forms.Padding(0);
            this.tutorialIcon_UC1.Name = "tutorialIcon_UC1";
            this.tutorialIcon_UC1.Padding = new System.Windows.Forms.Padding(7);
            this.tutorialIcon_UC1.Size = new System.Drawing.Size(37, 37);
            this.tutorialIcon_UC1.TabIndex = 0;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.ClientSize = new System.Drawing.Size(1145, 573);
            this.Controls.Add(this.tutorialIcon_UC3);
            this.Controls.Add(this.tutorialIcon_UC2);
            this.Controls.Add(this.tutorialIcon_UC1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private TutorialIcon_UC tutorialIcon_UC1;
        private TutorialIcon_UC tutorialIcon_UC2;
        private TutorialIcon_UC tutorialIcon_UC3;
    }
}

