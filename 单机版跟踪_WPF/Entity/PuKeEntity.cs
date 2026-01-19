using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace 单机版跟踪_WPF
{
    public class PuKeEntity
    {
        public int DianShu { get; set; }

        public int DianShu_Calc
        {
            get
            {
                if (DianShu > 10)
                {
                    return 10;
                }
                else
                {
                    return DianShu;
                }
            }
        }

        public string HuaSe { get; set; }
    }
}
