using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace thinger.IDCProject
{
    /// <summary>
    /// 通信数据类
    /// </summary>
    public class CommunicationService
    {
        private NModbusRTU nRTU = new NModbusRTU();
        public byte SlaveId { get; set; }
        //打开连接
        public bool OpenConnect(string portName,
            int baudRate = 9600, Parity parity = Parity.None,
        int dataBits = 8, StopBits stopBits = StopBits.One)
        {
            //this.SlaveId = slaveId;

            bool result = nRTU.Connect(portName, baudRate, parity, dataBits, stopBits);
            return result;
        }
        //关闭连接
        public void CloseConnect()
        {
            nRTU.DisConnect();
        }

        public Dictionary<string, THData> GetData(byte slaveId)
        {
            //【1】读取自带的温湿度
            byte[] dataBytes = nRTU.ReadHoldingRegisters(slaveId, 0, 4);
            if (dataBytes == null) return null;
            //【2】数值转化
            int t1 = BitConverter.ToInt16(new byte[] { dataBytes[0], dataBytes[1] }, 0);
            int h1 = BitConverter.ToInt16(new byte[] { dataBytes[2], dataBytes[3] }, 0);
            int t2 = BitConverter.ToInt16(new byte[] { dataBytes[4], dataBytes[5] }, 0);
            int h2 = BitConverter.ToInt16(new byte[] { dataBytes[6], dataBytes[7] }, 0);
            //【3】封装对象
            THData tHData1 = new THData();
            tHData1.Id = 1;
            tHData1.Temperatuer = t1 * 0.1;
            tHData1.Humidity = h1 * 0.1;
            THData tHData2 = new THData();
            tHData2.Id = 2;
            tHData2.Temperatuer = t2 * 0.1;
            tHData2.Humidity = h2 * 0.1;
            //【4】封装集合
            Dictionary<string, THData> dataDic = new Dictionary<string, THData>()
            {
                ["1号机房温湿度"] = tHData1,
                ["2号机房温湿度"] = tHData2,
            };
            Dictionary<string, THData> dataDic1 = new Dictionary<string, THData>() { };
            dataDic1.Add("1号机房温湿度", tHData1);
            dataDic1.Add("2号机房温湿度", tHData2);
            return dataDic;
        }

        /// <summary>
        /// 根据读取的寄存器值，计算出对应的仪表数据
        /// </summary>
        /// <param name="eVmin">模拟量工程值低限（变送器4ma对应的值）</param>
        /// <param name="eVmax">模拟量工程值高限（变送器20ma对应的值）</param>
        /// <param name="registerData">读取的工程量实际值</param>
        /// <param name="sensorMin">变送器量程低限（可以是负数）</param>
        /// <param name="sersorMax">变送器量程高限</param>
        /// <returns>返回转换后的仪表数据</returns>
        public float CalculateRealAIValue(ushort eVmin, ushort eVmax, ushort registerData, short sensorMin, short sersorMax)
        {
            //按照分辨率为12计算，也就是2的12次方=4096（20ma对应的值）
            //也就是0-20ma=0-4096，所以4-20ma=》819(eVmin)-4096(eVmax)
            //通用公式：（寄存器值-eVmin）/（eVmax-eVmin）= （x-sensorMin）/（sersorMax-sensorMin）
            float x = ((registerData - eVmin) * (sersorMax - sensorMin) * 1.0f / (eVmax - eVmin) * 1.0f + sensorMin * 1.0f);
            return x;
        }

        public List<float> ReadPressureData(byte slaveId)
        {
            //【1】读取压力数据
            byte[] dataArray = nRTU.ReadInputRegisters(slaveId, 0, 2);
            if (dataArray == null) return null;
            //【2】转换字节数据位整数值
            ushort data1 = BitConverter.ToUInt16(dataArray, 0);
            ushort data2 = BitConverter.ToUInt16(dataArray, 2);
            //【3】转化整数值为仪表数据
            float value1 = CalculateRealAIValue(4000, 20000, data1, 0, 30);
            float value2 = CalculateRealAIValue(4000, 20000, data2, 0, 30);
            //【4】封装泛型集合,返回泛型数据
            List<float> reault = new List<float> { value2, value1 };
            return reault;
        }

        /// <summary>
        /// 读取四个水泵运行状态
        /// </summary>
        /// <param name="slaveId"></param>
        /// <returns></returns>
        public bool[] ReadPumpStauts(byte slaveId)
        {
            return nRTU.ReadOutputCoils(slaveId, 0, 4);
        }

        /// <summary>
        /// 设置水泵启停（写入单线圈）
        /// </summary>
        /// <param name="slaveId">站地址</param>
        /// <param name="pumpAddress">单输入线圈地址</param>
        /// <param name="isRun">true或者false</param>
        /// <returns></returns>
        public bool StartOrStop(byte slaveId,ushort pumpAddress,bool isRun)
        {
            return nRTU.PreSetSingleCoil(slaveId, pumpAddress, isRun);
        }

    }
}
