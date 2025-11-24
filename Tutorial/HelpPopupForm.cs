using AxWMPLib;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WMPLib;
using System.Runtime.InteropServices;

namespace Tutorial
{
    public partial class HelpPopupForm : Form
    {
        private VideoTooltip_UC videoTooltip;
        private Label contentLabel;
        private Timer syncTimer;
        private List<ContentItem> contentList = new List<ContentItem>();
        private ProgressBar progressBar;
        private Stopwatch contentStopwatch;     // 자막만 있을 때 시간을 재는 스톱워치

        public List<TutorialConfig> TutorialList { get; set; }
        private int currentStepIndex = 0;

        public string VideoPath { get; set; }
        public string ContentPath { get; set; }
        public Control AnchorControl { get; set; }
        public int TargetWidth { get; set; }
        public int ParentX { get; set; }
        public int ParentY { get; set; }

        private int LastFormWidth  = 800;
        private int LastFormHeight = 290;
        private HelpPopupMode LastPopupMode = HelpPopupMode.VideoAndContent;

        private HelpPopupMode _displayMode = HelpPopupMode.VideoAndContent;
        public HelpPopupMode DisplayMode
        {
            get { return _displayMode; }
            set
            {
                _displayMode = value;

                // 기존 레이아웃 제거
                Control oldLayout = tpnl_Main.GetControlFromPosition(0, 0);

                if (oldLayout != null)
                {
                    tpnl_Main.Controls.Remove(oldLayout);
                    oldLayout.Dispose();
                }

                // 모드별로 레이아웃 초기화
                switch (_displayMode)
                {
                    case HelpPopupMode.VideoAndContent:
                        {
                            if (LastPopupMode == HelpPopupMode.ContentOnly)
                            {
                                this.MinimumSize = new Size(LastFormWidth, LastFormHeight);
                            }
                            else
                            {
                                this.MinimumSize = new Size(400, 225 + 5 + 60); // (400, 290)
                            }
                            LastPopupMode = HelpPopupMode.VideoAndContent;
                            InitializeLayout_VideoAndContent();
                            
                           
                            break;
                        }
                    case HelpPopupMode.VideoOnly:
                        {
                            if (LastPopupMode == HelpPopupMode.ContentOnly)
                            {
                                this.MinimumSize = new Size(LastFormWidth, LastFormHeight);
                            }
                            else
                            {
                                this.MinimumSize = new Size(400, 225 + 5); // (400, 230)
                            }
                            LastPopupMode = HelpPopupMode.VideoOnly;
                            InitializeLayout_VideoOnly();
                            
                            
                            break;
                        }
                    case HelpPopupMode.ContentOnly:
                        {
                            LastPopupMode = HelpPopupMode.ContentOnly;
                            InitializeLayout_ContentOnly();
                            this.MinimumSize = new Size(300, 125);
                            break;
                        }
                }
                ShowPopup();
            }
        }

        public HelpPopupForm()
        {
            InitializeComponent();
            InitializeSyncTimer();
            contentStopwatch = new Stopwatch();
         
        }
        
       
        /// <summary>
        /// 특정 인덱스의 튜토리얼 스텝을 로드하는  메서드
        /// </summary>
        private void LoadStep()
        {
            if (TutorialList == null || currentStepIndex < 0 || currentStepIndex >= TutorialList.Count)
            {
                return;
            }



            StopCurrentStep();

            TutorialConfig config = TutorialList[currentStepIndex];
            // 팝업의 속성 값을 새 스텝의 값으로 덮어쓰기
            VideoPath = config.VideoPath;
            ContentPath = config.ContentPath;
            TargetWidth = config.TargetWidth;
            Text = config.TitleText;
            DisplayMode = config.Mode;
        }

        public void ShowPopup()
        {
            ParseSrtFile(ContentPath); // 자막 로딩

            //this.Location = CalculatePopupPosition();

            syncTimer.Stop();

            syncTimer.Tick -= SyncTimer_Tick_VideoModes;
            syncTimer.Tick -= SyncTimer_Tick_ContentOnly;

            switch (_displayMode)
            {
                case HelpPopupMode.VideoOnly:
                case HelpPopupMode.VideoAndContent:
                    syncTimer.Tick += SyncTimer_Tick_VideoModes;
                    videoTooltip.PlayVideo(VideoPath);
                    break;
                case HelpPopupMode.ContentOnly:
                    syncTimer.Tick += SyncTimer_Tick_ContentOnly;
                    contentStopwatch.Restart();
                    ContentSizeandPosition(); // ContentOnly 모드는 즉시 크기/위치 설정
                    break;
            }

            syncTimer.Start();
        }

        // 현재 스텝의 미디어를 모두 중지하는 헬퍼 메서드
        private void StopCurrentStep()
        {
            syncTimer.Stop();
            contentStopwatch.Stop();

            if (_displayMode != HelpPopupMode.ContentOnly)
            {
                if (videoTooltip != null && videoTooltip.Player != null)
                {
                    videoTooltip.Player.PlayStateChange -= Player_PlayStateChange;
                    videoTooltip.Player.Ctlcontrols.stop();
                }

                // 비디오 플레이어 참조 확실히 제거 (Com 예외 발생 방지)
                videoTooltip = null;
            }
        }

        private void SetNavigation()
        {
            lbl_Count.Text = $"{currentStepIndex + 1} / {TutorialList.Count}";
            // 네비게이션 버튼 활성화/비활성화
            prebtn.Enabled = (currentStepIndex > 0);
            nextbtn.Enabled = (currentStepIndex < TutorialList.Count - 1);
        }

        //수정
        private void VideoSizeandPosition(int originalWidth, int originalHeight)
        {
            int newWidth = this.TargetWidth;
            int videoHeight = (int)(originalHeight * ((double)newWidth / originalWidth));
            int totalHeight = videoHeight;

            if (progressBar != null)
            {
                totalHeight += progressBar.Height; // 5
            }
            if (contentLabel != null)
            {
                totalHeight += contentLabel.Height; // 60
            }

            this.Size = new Size(newWidth, totalHeight);

            BringToFrontSafe();
        }

        private void ContentSizeandPosition()
        {
            this.Size = new Size(350, 125);

            BringToFrontSafe();
        }

        private Point CalculatePopupPosition()
        {
            // AnchorControl이 설정되어 있지 않으면 현재 위치 반환
            //if (AnchorControl == null)
            //{
            //    return this.Location;
            //}
                
            // 기준 컨트롤의 *화면 상* 왼쪽 위 좌표
            Point anchorScreenLocation = AnchorControl.PointToScreen(Point.Empty);

            // 팝업창이 나타날 왼쪽 아래 좌표를 계산
            int popupLeft = anchorScreenLocation.X - this.Width - 1;   // X는 기준 컨트롤 왼쪽
            int popupTop = anchorScreenLocation.Y + AnchorControl.Height + 1; // Y는 기준 컨트롤 아래쪽

            // 계산된 위치를 반환 (화면 밖으로 나가지 않도록 보정)
            Point popupPositon = new Point(Math.Max(0, popupLeft), Math.Max(0, popupTop));

            return popupPositon;
        }

        // 안전하게 BringToFront를 호출하는 헬퍼 메서드
        private void BringToFrontSafe()
        {
            if (this.IsHandleCreated)
            {
                this.BeginInvoke((Action)(() => this.BringToFront()));
            }
            else
            {
                this.HandleCreated += (s, e) =>
                {
                    this.BeginInvoke((Action)(() => this.BringToFront()));
                };
            }
        }

        private void InitializeSyncTimer()
        {
            syncTimer = new Timer
            {
                Interval = 100  // 0.1초마다 체크
            };
        }

        // SRT 자막 파일을 읽어 contentList에 채워 넣는 메서드
        private void ParseSrtFile(string path)
        {
            contentList.Clear();
            if (!File.Exists(path)) { return; }

            try
            {
                string fileContent = File.ReadAllText(path, Encoding.UTF8);
                string[] blocks = fileContent.Split(new[] { "\r\n\r\n", "\n\n" }, StringSplitOptions.RemoveEmptyEntries);

                foreach (string block in blocks)
                {
                    string[] lines = block.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
                    if (lines.Length < 3) continue;

                    // 시간 정보 추출
                    string[] timeParts = lines[1].Split(new[] { " --> " }, StringSplitOptions.None);
                    if (timeParts.Length != 2) continue;

                    // 밀리초 무시
                    string startRaw = timeParts[0].Split(',')[0].Trim();    // "00:01:23,456" → "00:01:23"
                    string endRaw = timeParts[1].Split(',')[0].Trim();

                    contentList.Add(new ContentItem
                    {
                        StartTime = TimeSpan.ParseExact(startRaw, @"hh\:mm\:ss", null),
                        EndTime = TimeSpan.ParseExact(endRaw, @"hh\:mm\:ss", null),
                        ContentText = string.Join("\n", lines.Skip(2))
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("자막 파일을 읽는 중 오류가 발생했습니다: " + ex.Message);
            }
        }

        // 자막 업데이트
        private void UpdateContentText(TimeSpan currentTime)
        {
            if ((DisplayMode == HelpPopupMode.ContentOnly || DisplayMode == HelpPopupMode.VideoAndContent) && contentLabel != null)
            {
                ContentItem currentContentItem = contentList.FirstOrDefault(s => currentTime >= s.StartTime && currentTime <= s.EndTime);
                contentLabel.Text = currentContentItem?.ContentText ?? "";
            }
        }
        #region Layout
        private void InitializeLayout_VideoAndContent()
        {
            TableLayoutPanel layoutPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Margin = Padding.Empty,
                RowCount = 3,
                ColumnCount = 1,
            };

            layoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); // 영상 영역
            layoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 5));  // 진행 상태바
            layoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 60)); // 자막 영역
            layoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            Panel videoPanel = CreateVideoPanel();
            progressBar = CreateProgressBar();
            contentLabel = CreateContentLabel();

            layoutPanel.Controls.Add(videoPanel, 0, 0);
            layoutPanel.Controls.Add(progressBar, 0, 1);
            layoutPanel.Controls.Add(contentLabel, 0, 2);

            tpnl_Main.Controls.Add(layoutPanel, 0, 0);
        }

        private void InitializeLayout_VideoOnly()
        {
            TableLayoutPanel layoutPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Margin = Padding.Empty,
                RowCount = 2,
                ColumnCount = 1,
            };

            layoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); // 영상 영역
            layoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 5));  // 진행 상태바
            layoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            Panel videoPanel = CreateVideoPanel();
            progressBar = CreateProgressBar();

            layoutPanel.Controls.Add(videoPanel, 0, 0);
            layoutPanel.Controls.Add(progressBar, 0, 1);

            tpnl_Main.Controls.Add(layoutPanel, 0, 0);
        }

        private void InitializeLayout_ContentOnly()
        {
            TableLayoutPanel layoutPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Margin = Padding.Empty,
                RowCount = 2,
                ColumnCount = 1,
            };

            layoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); // 자막 영역
            layoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 5));  // 진행 상태바
            layoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            contentLabel = CreateContentLabel();
            progressBar = CreateProgressBar();

            layoutPanel.Controls.Add(contentLabel, 0, 0);
            layoutPanel.Controls.Add(progressBar, 0, 1);

            tpnl_Main.Controls.Add(layoutPanel, 0, 0);
        }

        // 영상 패널
        private Panel CreateVideoPanel()
        {
            videoTooltip = new VideoTooltip_UC { Dock = DockStyle.Fill };

            videoTooltip.Player.PlayStateChange += Player_PlayStateChange;

            Panel panel = new Panel
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None,
                Margin = Padding.Empty,
                Padding = new Padding(0, 0, 0, 1),
                //BackColor = Color.FromArgb(160, 160, 160) // 이 색상은 border를 표현하기 위한 패널의 배경색
                BackColor = Color.DimGray
            };

            panel.Controls.Add(videoTooltip);
            return panel;
        }

        // 진행 바
        private ProgressBar CreateProgressBar()
        {
            progressBar = new ProgressBar
            {
                Dock = DockStyle.Fill,
                Minimum = 0,
                Maximum = 100,
                Value = 0,
                //ForeColor = Color.SlateGray,
                //BackColor = Color.LightGray,
                Margin = Padding.Empty
            };

            return progressBar;
        }

        // 자막 라벨
        private Label CreateContentLabel()
        {
            contentLabel = new Label
            {
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.FromArgb(20, 20, 60),
                BackColor = Color.FromArgb(220, 220, 220),
                Font = new Font("맑은 고딕", 9F, FontStyle.Bold),
                Padding = new Padding(5),
                Margin = Padding.Empty
            };

            return contentLabel;
        }
        #endregion
        #region 이벤트
        // 비디오 모드 전용 타이머 틱 핸들러
        private void SyncTimer_Tick_VideoModes(object sender, EventArgs e)
        {
            try
            {
                if (videoTooltip == null) { return; }
                AxWindowsMediaPlayer player = videoTooltip.Player;

                // 플레이어 유효성 검사
                if (player == null || player.currentMedia == null || player.playState != WMPPlayState.wmppsPlaying)
                {
                    return;
                }

                TimeSpan currentTime = TimeSpan.FromSeconds(player.Ctlcontrols.currentPosition);
                double duration = player.currentMedia?.duration ?? 0;
                UpdateProgressBar(currentTime, TimeSpan.FromSeconds(duration));

                // VideoAndContent 모드일 때만 자막 업데이트
                if (DisplayMode == HelpPopupMode.VideoAndContent)
                {
                    UpdateContentText(currentTime);
                }
            }
            catch (System.Runtime.InteropServices.InvalidComObjectException)
            {
                syncTimer?.Stop(); // 안전하게 타이머 중지
            }
            catch (Exception ex)
            {
                Debug.WriteLine("SyncTimer_Tick_VideoModes 예외: " + ex.Message);
            }
        }

        // 자막 전용 모드 타이머 틱 핸들러
        private void SyncTimer_Tick_ContentOnly(object sender, EventArgs e)
        {
            TimeSpan currentTime = contentStopwatch.Elapsed;
            TimeSpan totalContentDuration = contentList.Any() ? contentList.Last().EndTime : TimeSpan.Zero;
            UpdateProgressBar(currentTime, totalContentDuration);
            UpdateContentText(currentTime); // 자막 업데이트
        }

        // 영상 시작하는 순간, 팝업이 보이게 하기 위한 메서드
        private void Player_PlayStateChange(object sender, _WMPOCXEvents_PlayStateChangeEvent e)
        {
           
        }

        private void UpdateProgressBar(TimeSpan currentTime, TimeSpan totalDuration)
        {
            if (progressBar == null || totalDuration <= TimeSpan.Zero)
            {
                return;
            }

            int progressValue = (int)(currentTime.TotalSeconds / totalDuration.TotalSeconds * 100);
            progressBar.Value = Math.Min(progressBar.Maximum, Math.Max(progressBar.Minimum, progressValue));

            if (progressBar.Maximum <= progressBar.Value)
            {
                contentStopwatch.Restart();
            }
        }

        private void preButton_Click(object sender, EventArgs e)
        {
            currentStepIndex = currentStepIndex - 1;
            SetNavigation();
            LoadStep(); 
        }

        private void nextButton_Click(object sender, EventArgs e)
        {
            currentStepIndex = currentStepIndex + 1;
            SetNavigation();
            LoadStep(); 
        }

        private void HelpPopupForm_Shown(object sender, EventArgs e)
        {
            SetNavigation();
           
                // UI 컨트롤은 UI 스레드에서만 접근해야 하므로 BeginInvoke를 사용합니다.
                this.BeginInvoke((Action)(() => {
                    // 크기와 위치를 먼저 설정합니다.
                    switch (_displayMode)
                    {
                        case HelpPopupMode.VideoAndContent:
                            {
                                VideoSizeandPosition(800, 580);
                                break;
                            }
                        case HelpPopupMode.VideoOnly:
                            {
                                VideoSizeandPosition(800, 460);
                                break;
                            }
                        case HelpPopupMode.ContentOnly:
                            {
                                ContentSizeandPosition();
                                break;
                            }
                    }
                        
                }));
            
            LoadStep();
            SetFormLocation();
        }

        private void SetFormLocation()
        {
          

            this.Location = new Point(ParentX , ParentY);
        }


        #endregion

        private void HelpPopupForm_SizeChanged(object sender, EventArgs e)
        {
            if(_displayMode != HelpPopupMode.ContentOnly)
            {
                LastFormHeight = this.Height;
                LastFormWidth  = this.Width;
            }
        }
    }
}
