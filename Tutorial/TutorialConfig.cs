using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tutorial
{
    public class TutorialConfig
    {
        public int PopupIndex { get; set; }
        public string TitleText { get; set; }
        public string VideoPath { get; set; }
        public string ContentPath { get; set; }
        public HelpPopupMode Mode { get; set; }
        public int TargetWidth { get; set; } = 800;

        private string tutorialFolderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "튜토리얼");

        public List<TutorialConfig> TutorialConfigListInfo()
        {
            List<TutorialConfig> tutorialSetupList = new List<TutorialConfig>
            {
                new TutorialConfig
                {
                    PopupIndex = 1,
                    TitleText = "login",
                    VideoPath = Path.Combine(tutorialFolderPath, "login_final.mp4"),
                    ContentPath = Path.Combine(tutorialFolderPath, "login.srt"),
                    Mode = HelpPopupMode.VideoAndContent,
                    //TargetWidth = 800
                },
                new TutorialConfig
                {
                    PopupIndex = 2,
                    TitleText = "home",
                    VideoPath = Path.Combine(tutorialFolderPath, "home_final.mp4"),
                    ContentPath = Path.Combine(tutorialFolderPath, "home.srt"),
                    Mode = HelpPopupMode.VideoAndContent,
                    //TargetWidth = 350
                },
                new TutorialConfig
                {
                    PopupIndex = 3,
                    TitleText = "튜토리얼 Test",
                    VideoPath = Path.Combine(tutorialFolderPath, "insert_to_data.mp4"),
                    ContentPath = Path.Combine(tutorialFolderPath, "insert_to_data.srt"),
                    Mode = HelpPopupMode.VideoAndContent,
                    //TargetWidth = 350
                },
                new TutorialConfig
                {
                    PopupIndex = 4,
                    TitleText = "튜토리얼 Test",
                    VideoPath = Path.Combine(tutorialFolderPath, "checkbox_selected.mp4"),
                    ContentPath = Path.Combine(tutorialFolderPath, "checkbox_selected.srt"),
                    Mode = HelpPopupMode.VideoAndContent,
                    //TargetWidth = 350
                },
                new TutorialConfig
                {
                    PopupIndex = 5,
                    TitleText = "튜토리얼 Test",
                    VideoPath = Path.Combine(tutorialFolderPath, "selected_seosor_data.mp4"),
                    ContentPath = Path.Combine(tutorialFolderPath, "selected_sensor_data.srt"),
                    Mode = HelpPopupMode.VideoAndContent,
                    //TargetWidth = 350
                },
                new TutorialConfig
                {
                    PopupIndex = 6,
                    TitleText = "튜토리얼 Test",
                    VideoPath = Path.Combine(tutorialFolderPath, "login_final.mp4"),
                    ContentPath = Path.Combine(tutorialFolderPath, "login.srt"),
                    Mode = HelpPopupMode.VideoAndContent,
                    //TargetWidth = 350
                },
                new TutorialConfig
                {
                    PopupIndex = 7,
                    TitleText = "튜토리얼 Test",
                    VideoPath = Path.Combine(tutorialFolderPath, "home_final.mp4"),
                    ContentPath = Path.Combine(tutorialFolderPath, "home.srt"),
                    Mode = HelpPopupMode.VideoAndContent,
                    //TargetWidth = 350
                },
                new TutorialConfig
                {
                    PopupIndex = 8,
                    TitleText = "튜토리얼 Test",
                    VideoPath = null,
                    ContentPath = Path.Combine(tutorialFolderPath, "Intro.srt"),
                    Mode = HelpPopupMode.ContentOnly,
                    //TargetWidth = 0
                },
                new TutorialConfig
                {
                    PopupIndex = 9,
                    TitleText = "튜토리얼 Test",
                    VideoPath = Path.Combine(tutorialFolderPath, "login.mp4"),
                    ContentPath = null,
                    Mode = HelpPopupMode.VideoOnly,
                    //TargetWidth = 350
                },
                new TutorialConfig
                {
                    PopupIndex = 10,
                    TitleText = "튜토리얼 Test",
                    VideoPath = Path.Combine(tutorialFolderPath, "login_480.mp4"),
                    ContentPath = null,
                    Mode = HelpPopupMode.VideoOnly,
                    //TargetWidth = 350
                },
                new TutorialConfig
                {
                    PopupIndex = 11,
                    TitleText = "튜토리얼 Test",
                    VideoPath = Path.Combine(tutorialFolderPath, "home.mp4"),
                    ContentPath = null,
                    Mode = HelpPopupMode.VideoOnly,
                    //TargetWidth = 350
                },
                new TutorialConfig
                {
                    PopupIndex = 12,
                    TitleText = "튜토리얼 Test",
                    VideoPath = Path.Combine(tutorialFolderPath, "home_480.mp4"),
                    ContentPath = null,
                    Mode = HelpPopupMode.VideoOnly,
                    //TargetWidth = 350
                },
                new TutorialConfig
                {
                    PopupIndex = 13,
                    TitleText = "계측데이터 입력",
                    VideoPath = Path.Combine(tutorialFolderPath, "계측데이터 입력_720_내보내기.mp4"),
                    ContentPath = null,
                    Mode = HelpPopupMode.VideoOnly,
                    //TargetWidth = 350
                },
                new TutorialConfig
                {
                    PopupIndex = 14,
                    TitleText = "계측데이터 입력",
                    VideoPath = Path.Combine(tutorialFolderPath, "계측데이터 입력_720_내보내기_마크 제거.mp4"),
                    ContentPath = null,
                    Mode = HelpPopupMode.VideoOnly,
                    //TargetWidth = 350
                },
                new TutorialConfig
                {
                    PopupIndex = 15,
                    TitleText = "계측데이터 입력",
                    VideoPath = Path.Combine(tutorialFolderPath, "계측데이터 입력하기_1080.mp4"),
                    ContentPath = null,
                    Mode = HelpPopupMode.VideoOnly,
                    //TargetWidth = 350
                },
                new TutorialConfig
                {
                    PopupIndex = 16,
                    TitleText = "계측데이터 입력",
                    VideoPath = Path.Combine(tutorialFolderPath, "계측데이터 입력_480.mp4"),
                    ContentPath = null,
                    Mode = HelpPopupMode.VideoOnly,
                    //TargetWidth = 350
                },
                new TutorialConfig
                {
                    PopupIndex = 17,
                    TitleText = "계측데이터 입력",
                    VideoPath = Path.Combine(tutorialFolderPath, "계측데이터 입력_내보내기.mp4"),
                    ContentPath = Path.Combine(tutorialFolderPath, "계측데이터 입력.srt"),
                    Mode = HelpPopupMode.VideoAndContent,
                    //TargetWidth = 350
                },
                new TutorialConfig
                {
                    PopupIndex = 18,
                    TitleText = "데이터 조회",
                    VideoPath = Path.Combine(tutorialFolderPath, "데이터 조회_내보내기.mp4"),
                    ContentPath = Path.Combine(tutorialFolderPath, "데이터 조회.srt"),
                    Mode = HelpPopupMode.VideoAndContent,
                    //TargetWidth = 350
                },
                new TutorialConfig
                {
                    PopupIndex = 19,
                    TitleText = "전체 선택 및 해제",
                    VideoPath = Path.Combine(tutorialFolderPath, "전체선택및해제_내보내기.mp4"),
                    ContentPath = Path.Combine(tutorialFolderPath, "전체선택및해제.srt"),
                    Mode = HelpPopupMode.VideoAndContent,
                    //TargetWidth = 350
                },
                new TutorialConfig
                {
                    PopupIndex = 20,
                    TitleText = "기간별 지정 및 평균 조회",
                    VideoPath = Path.Combine(tutorialFolderPath, "날짜및평균조회_내보내기.mp4"),
                    ContentPath = Path.Combine(tutorialFolderPath, "날짜및평균조회.srt"),
                    Mode = HelpPopupMode.VideoAndContent,
                    //TargetWidth = 350
                },
                new TutorialConfig
                {
                    PopupIndex = 21,
                    TitleText = "절사후 이상치 제거 전",
                    VideoPath = Path.Combine(tutorialFolderPath, "절사후_이상치제거전_내보내기.mp4"),
                    ContentPath = Path.Combine(tutorialFolderPath, "절사후_이상치제거전.srt"),
                    Mode = HelpPopupMode.VideoAndContent,
                    //TargetWidth = 350
                },
                new TutorialConfig
                {
                    PopupIndex = 22,
                    TitleText = "이상치 제거",
                    VideoPath = Path.Combine(tutorialFolderPath, "이상치제거_내보내기.mp4"),
                    ContentPath = Path.Combine(tutorialFolderPath, "이상치제거.srt"),
                    Mode = HelpPopupMode.VideoAndContent,
                    //TargetWidth = 350
                },
                new TutorialConfig
                {
                    PopupIndex = 23,
                    TitleText = "종합평가",
                    VideoPath = Path.Combine(tutorialFolderPath, "종합평가_내보내기.mp4"),
                    ContentPath = Path.Combine(tutorialFolderPath, "종합평가.srt"),
                    Mode = HelpPopupMode.VideoAndContent,
                    //TargetWidth = 350
                },
                new TutorialConfig
                {
                    PopupIndex = 24,
                    TitleText = "차트설정1",
                    VideoPath = Path.Combine(tutorialFolderPath, "차트설정_시리즈변경_내보내기.mp4"),
                    ContentPath = Path.Combine(tutorialFolderPath, "차트설정_시리즈변경.srt"),
                    Mode = HelpPopupMode.VideoAndContent,
                    //TargetWidth = 350
                },
                new TutorialConfig
                {
                    PopupIndex = 25,
                    TitleText = "차트설정2",
                    VideoPath = Path.Combine(tutorialFolderPath, "차트설정_배경변경_내보내기.mp4"),
                    ContentPath = Path.Combine(tutorialFolderPath, "차트설정_배경변경.srt"),
                    Mode = HelpPopupMode.VideoAndContent,
                    //TargetWidth = 350
                },
                new TutorialConfig
                {
                    PopupIndex = 26,
                    TitleText = "차트설정3",
                    VideoPath = Path.Combine(tutorialFolderPath, "차트설정_포인트스타일변경_내보내기.mp4"),
                    ContentPath = Path.Combine(tutorialFolderPath, "차트설정_포인트스타일변경.srt"),
                    Mode = HelpPopupMode.VideoAndContent,
                    //TargetWidth = 350
                },
                new TutorialConfig
                {
                    PopupIndex = 27,
                    TitleText = "차트설정4",
                    VideoPath = Path.Combine(tutorialFolderPath, "차트설정_데이터확인_내보내기.mp4"),
                    ContentPath = Path.Combine(tutorialFolderPath, "차트설정_데이터확인.srt"),
                    Mode = HelpPopupMode.VideoAndContent,
                    //TargetWidth = 350
                },
                new TutorialConfig
                {
                    PopupIndex = 28,
                    TitleText = "차트설정5",
                    VideoPath = Path.Combine(tutorialFolderPath, "차트설정_외부파일저장_내보내기.mp4"),
                    ContentPath = Path.Combine(tutorialFolderPath, "차트설정_외부파일저장.srt"),
                    Mode = HelpPopupMode.VideoAndContent,
                    //TargetWidth = 350
                },
                new TutorialConfig
                {
                    PopupIndex = 29,
                    TitleText = "계측자료분석_연계분석",
                    VideoPath = Path.Combine(tutorialFolderPath, "계측자료분석_연계분석_내보내기.mp4"),
                    ContentPath = Path.Combine(tutorialFolderPath, "계측자료분석_연계분석.srt"),
                    Mode = HelpPopupMode.VideoAndContent,
                    //TargetWidth = 350
                },
                new TutorialConfig
                {
                    PopupIndex = 30,
                    TitleText = "보고서작성_조회",
                    VideoPath = Path.Combine(tutorialFolderPath, "보고서작성_조회_내보내기.mp4"),
                    ContentPath = Path.Combine(tutorialFolderPath, "보고서작성_조회.srt"),
                    Mode = HelpPopupMode.VideoAndContent,
                    //TargetWidth = 350
                },
                new TutorialConfig
                {
                    PopupIndex = 31,
                    TitleText = "보고서작성_전체저장",
                    VideoPath = Path.Combine(tutorialFolderPath, "보고서작성_전체저장_내보내기.mp4"),
                    ContentPath = Path.Combine(tutorialFolderPath, "보고서작성_전체저장.srt"),
                    Mode = HelpPopupMode.VideoAndContent,
                    //TargetWidth = 350
                }

            };

            // PopupIndex 순서대로 정렬하여 반환
            tutorialSetupList = tutorialSetupList.OrderBy(cfg => cfg.PopupIndex).ToList();

            return tutorialSetupList;
        }
    }
}
