using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tutorial
{
    class ContentItem
    {
        public TimeSpan StartTime { get; set; } // 자막 시작 시간
        public TimeSpan EndTime { get; set; }   // 자막 종료 시간
        public string ContentText { get; set; } // 자막 내용
    }
}
