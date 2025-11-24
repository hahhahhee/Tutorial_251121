namespace Tutorial
{
    partial class HelpPopupForm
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

        #region 구성 요소 디자이너에서 생성한 코드

        /// <summary> 
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            this.bottonpnl = new System.Windows.Forms.Panel();
            this.lbl_Count = new System.Windows.Forms.Label();
            this.nextbtn = new System.Windows.Forms.Button();
            this.prebtn = new System.Windows.Forms.Button();
            this.tpnl_Main = new System.Windows.Forms.TableLayoutPanel();
            this.bottonpnl.SuspendLayout();
            this.tpnl_Main.SuspendLayout();
            this.SuspendLayout();
            // 
            // bottonpnl
            // 
            this.bottonpnl.Controls.Add(this.lbl_Count);
            this.bottonpnl.Controls.Add(this.nextbtn);
            this.bottonpnl.Controls.Add(this.prebtn);
            this.bottonpnl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bottonpnl.Location = new System.Drawing.Point(1, 369);
            this.bottonpnl.Margin = new System.Windows.Forms.Padding(0);
            this.bottonpnl.Name = "bottonpnl";
            this.bottonpnl.Size = new System.Drawing.Size(526, 20);
            this.bottonpnl.TabIndex = 0;
            // 
            // lbl_Count
            // 
            this.lbl_Count.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_Count.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lbl_Count.Location = new System.Drawing.Point(33, 0);
            this.lbl_Count.Name = "lbl_Count";
            this.lbl_Count.Size = new System.Drawing.Size(460, 20);
            this.lbl_Count.TabIndex = 2;
            this.lbl_Count.Text = "0 / 0";
            this.lbl_Count.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // nextbtn
            // 
            this.nextbtn.Dock = System.Windows.Forms.DockStyle.Right;
            this.nextbtn.Font = new System.Drawing.Font("굴림", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.nextbtn.Location = new System.Drawing.Point(493, 0);
            this.nextbtn.Name = "nextbtn";
            this.nextbtn.Size = new System.Drawing.Size(33, 20);
            this.nextbtn.TabIndex = 1;
            this.nextbtn.Text = ">>";
            this.nextbtn.UseVisualStyleBackColor = true;
            this.nextbtn.Click += new System.EventHandler(this.nextButton_Click);
            // 
            // prebtn
            // 
            this.prebtn.Dock = System.Windows.Forms.DockStyle.Left;
            this.prebtn.Font = new System.Drawing.Font("굴림", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.prebtn.Location = new System.Drawing.Point(0, 0);
            this.prebtn.Name = "prebtn";
            this.prebtn.Size = new System.Drawing.Size(33, 20);
            this.prebtn.TabIndex = 0;
            this.prebtn.Text = "<<";
            this.prebtn.UseVisualStyleBackColor = true;
            this.prebtn.Click += new System.EventHandler(this.preButton_Click);
            // 
            // tpnl_Main
            // 
            this.tpnl_Main.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            this.tpnl_Main.ColumnCount = 1;
            this.tpnl_Main.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tpnl_Main.Controls.Add(this.bottonpnl, 0, 1);
            this.tpnl_Main.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tpnl_Main.Location = new System.Drawing.Point(0, 0);
            this.tpnl_Main.Margin = new System.Windows.Forms.Padding(0);
            this.tpnl_Main.Name = "tpnl_Main";
            this.tpnl_Main.RowCount = 2;
            this.tpnl_Main.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tpnl_Main.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tpnl_Main.Size = new System.Drawing.Size(528, 390);
            this.tpnl_Main.TabIndex = 1;
            // 
            // HelpPopupForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(528, 390);
            this.Controls.Add(this.tpnl_Main);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Margin = new System.Windows.Forms.Padding(0);
            this.MinimizeBox = false;
            this.Name = "HelpPopupForm";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "튜토리얼";
            this.Shown += new System.EventHandler(this.HelpPopupForm_Shown);
            this.SizeChanged += new System.EventHandler(this.HelpPopupForm_SizeChanged);
            this.bottonpnl.ResumeLayout(false);
            this.tpnl_Main.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel bottonpnl;
        private System.Windows.Forms.Label lbl_Count;
        private System.Windows.Forms.Button nextbtn;
        private System.Windows.Forms.Button prebtn;
        private System.Windows.Forms.TableLayoutPanel tpnl_Main;
    }
}