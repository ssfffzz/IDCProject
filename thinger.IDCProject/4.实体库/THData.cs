using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace thinger.IDCProject
{
    public class THData
    {
        /// <summary>
        /// 机房温湿度实体类
        /// </summary>
        public int Id { get; set; }//设备ID
        public double Temperatuer { get; set; }//温度
        public double Humidity { get; set; }//湿度

    }
}
