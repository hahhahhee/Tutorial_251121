using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tutorial
{
    public partial class Form1 : Form
    {
        TutorialConfig tutorialConfig = new TutorialConfig();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            List<TutorialConfig> tutorialInfoList = tutorialConfig.TutorialConfigListInfo();

            tutorialIcon_UC3.SetTutorialInfoList(tutorialInfoList,null);

            // 해당 인덱스꺼만 가져오고 싶으면
            List<int> targetIndexList = new List<int> { 17, 18, 19, 20, 21, 22, 23, 24, 25, 26, 27, 28, 29, 30, 31 };

            tutorialIcon_UC2.SetTutorialInfoList(tutorialInfoList, targetIndexList);
        }

    }
}
