using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tutorial
{
    public partial class TutorialIcon_UC : UserControl
    {
        HelpPopupForm popupForm = null;
        private List<TutorialConfig> tutorialInfoList = new List<TutorialConfig>();

        public TutorialIcon_UC()
        {
            InitializeComponent();
        }

        /// <summary>
        /// 해당 화면에 표출할 튜토리얼(영상+제목) 목록을 설정합니다.
        /// </summary>
        /// <param name="tutorialInfo">전체 튜토리얼 정보 목록 (영상/자막 경로 포함)</param>
        /// <param name="select_tutorialIndexList">해당 화면에 보여줄 튜토리얼의 Index 목록</param>
        public void SetTutorialInfoList(List<TutorialConfig> tutorialInfo , List<int> select_tutorialIndexList)
        {
            if(select_tutorialIndexList == null || select_tutorialIndexList.Count == 0)
            {
                tutorialInfoList = tutorialInfo;
            }
            else
            {
                tutorialInfoList = tutorialInfo.Where(config => select_tutorialIndexList.Contains(config.PopupIndex)).ToList();
            }
        }

        /// <summary>
        /// 튜토리얼 화면을 띄우는 메서드
        /// </summary>
        private void showPopupForm()
        {
            popupForm = new HelpPopupForm();

            popupForm.AnchorControl = this;
            popupForm.TutorialList = tutorialInfoList;
            popupForm.ParentX = this.Location.X;
            popupForm.ParentY = this.Location.Y;
            // 폼이 닫히면(FormClosed) currentPopup 변수를 'null'로 초기화합니다.
            popupForm.FormClosed += (s, args) => popupForm = null;
            popupForm.Show();
        }

        #region Event
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (tutorialInfoList == null || tutorialInfoList.Count == 0)
            {
                return;
            }

            if (popupForm == null)
            {
                showPopupForm();
            }
            else
            {
                popupForm.Close();
            }
        }
        #endregion


    }
}
