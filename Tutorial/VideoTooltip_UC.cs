using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AxWMPLib;
using System.IO;
using WMPLib;

namespace Tutorial
{
    public partial class VideoTooltip_UC : UserControl
    {
        // 읽기 전용 접근 허용
        public AxWindowsMediaPlayer Player => axWindowsMediaPlayer1;

        public VideoTooltip_UC()
        {
            InitializeComponent();
            axWindowsMediaPlayer1.uiMode = "none";
            axWindowsMediaPlayer1.settings.autoStart = true;
            axWindowsMediaPlayer1.settings.setMode("loop", true);

            this.Dock = DockStyle.Fill;
        }

        public void PlayVideo(string videoPath)
        {
            if (File.Exists(videoPath))
            {
                axWindowsMediaPlayer1.URL = videoPath;
            }
            else
            {
                MessageBox.Show($"해당 경로에 파일이 없습니다 :\n[{videoPath}]", "파일 없음 오류");
            }
        }

        public void StopVideo()
        {
            if (this.Player != null)
            {
                this.Player.Ctlcontrols.stop();
            }
        }
    }
}
