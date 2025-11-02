using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace thinger.IDCProject
{
    public class PressureData
    {
        /// <summary>
        /// 压力和水泵数据
        /// </summary>
        public string CollectionTime { get; set; }//采集时间
        public double PressureIn { get; set; }//进水压力
        public double PressureOut { get; set; }//出水压力
        public string PressureStatus { get; set; }//压力状态


    }
}
