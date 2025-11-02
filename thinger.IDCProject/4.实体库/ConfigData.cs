using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace thinger.IDCProject
{
    /// <summary>
    /// 通信配置类
    /// </summary>
    [Serializable]
    public class ConfigData
    {
        public byte SlaveId { get; set; }//站地址
        public string PortName { get; set; }//串口号
        public uint BaudRate { get; set; }//波特率
        /// <summary>
        /// 校验位，为了方便存储使用字符串
        /// </summary>
        public string Parity { get; set; }
        public byte DataBits { get; set; }//数据位
        public string StopBits { get; set; }//停止位

    }
}
