using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace 单机版跟踪_WPF
{
    [Serializable]
    public class LuZhiEntity
    {
        public int Column { get; set; }

        public int Count { get; set; }

        public Dictionary<int, DaLuEntity> List { get; set; }
    }

    [Serializable]
    public class DaLuEntity
    {
        public int row { get; set; }

        public int RealRow { get; set; }

        public int Column { get; set; }

        public string Result { get; set; }

        public string RealResult { get; set; }

        public string Url { get; set; }

        public int Times { get; set; }

        public int RealColumn { get; set; }

        public int DianShu { get; set; }

        public int JiYing { get; set; }

        public List<string> HeList { get; set; }
    }
}
