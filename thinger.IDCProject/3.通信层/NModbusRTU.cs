using Modbus.Device;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace thinger.IDCProject
{
    /// <summary>
    /// NModbus4开源库的二次封装
    /// </summary>
    public class NModbusRTU
    {
        private SerialPort serialPort;//声明《.NET串口》对象        
        private ModbusSerialMaster master;//声明《Modbus（协议）串口主设备》对象

        #region 连接串口与关闭串口
        public bool Connect(string portName,
            int baudRate = 9600, Parity parity = Parity.None,
        int dataBits = 8, StopBits stopBits = StopBits.One)
        {
            if (this.serialPort != null && this.serialPort.IsOpen)
            {
                this.serialPort.Close();
            }
            try
            {   //创建.NET串口对象
                this.serialPort =
                    new SerialPort(portName,
                    baudRate, parity, dataBits, stopBits);
                //设置串口读写超时时间（防止长时间卡主，单位毫秒）
                this.serialPort.ReadTimeout = 1000;
                this.serialPort.WriteTimeout = 1000;
                this.serialPort.Open();//打开.NET串口
                //使用《Modbus串口工厂方法》创建《Modbus串口主设备》对象
                master = ModbusSerialMaster.CreateRtu(this.serialPort);
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("【打开串口】失败：" + ex.Message);
            }
        }

        public void DisConnect()
        {
            //关闭.NET串口连接
            if (this.serialPort != null && this.serialPort.IsOpen)
            {
                this.serialPort.Close();
            }
            master = null; //设置《Modbus串口对象为空》
        }
        #endregion

        #region  通信7个核心方法
        /// <summary>
        /// 读取输出线圈
        /// </summary>
        /// <param name="slaveId">站地址</param>
        /// <param name="start">起始线圈地址</param>
        /// <param name="length">长度</param>
        /// <returns>返回数据</returns>
        public bool[] ReadOutputCoils(byte slaveId, ushort start, ushort length)
        {
            try
            {
                bool[] data = this.master.ReadCoils(slaveId, start, length);
                return data;
            }
            catch (Exception ex)
            {
                throw new Exception("【读取输出线圈】失败：" + ex.Message);
            }
        }

        /// <summary>
        /// 读取输入线圈 
        /// </summary>
        /// <param name="slaveId">站地址</param>
        /// <param name="start">起始线圈地址</param>
        /// <param name="length">长度</param>
        /// <returns>返回数据</returns>
        public bool[] ReadInputCoils(byte slaveId, ushort start, ushort length)
        {
            try
            {
                bool[] data = this.master.ReadInputs(slaveId, start, length);
                return data;
            }
            catch (Exception ex)
            {
                throw new Exception("【读取输入线圈】失败：" + ex.Message);
            }
        }

        /// <summary>
        /// 读取输出寄存器
        /// </summary>
        /// <param name="slaveId">站地址</param>
        /// <param name="start">开始寄存器地址</param>
        /// <param name="length">数量</param>
        /// <returns>返回字节数组</returns>
        public byte[] ReadHoldingRegisters(byte slaveId, ushort start, ushort length)
        {
            try
            {
                ushort[] data = this.master.ReadHoldingRegisters(slaveId, start, length);

                List<byte> result = new List<byte>();
                foreach (var item in data)
                {
                    result.AddRange(BitConverter.GetBytes(item));
                }
                return result.ToArray();
            }
            catch (Exception ex)
            {
                throw new Exception("【读取输出寄存器】失败：" + ex.Message);
            }
        }

        /// <summary>
        /// 读取输入寄存器
        /// </summary>
        /// <param name="slaveId">站地址</param>
        /// <param name="start">开始寄存器地址</param>
        /// <param name="length">数量</param>
        /// <returns>返回字节数组</returns>
        public byte[] ReadInputRegisters(byte slaveId, ushort start, ushort length)
        {
            try
            {
                ushort[] data = this.master.ReadInputRegisters(slaveId, start, length);

                List<byte> result = new List<byte>();
                foreach (var item in data)
                {
                    result.AddRange(BitConverter.GetBytes(item));
                }
                return result.ToArray();
            }
            catch (Exception ex)
            {
                throw new Exception("【读取输入寄存器】失败：" + ex.Message);
            }
        }

        /// <summary>
        /// 预置单线圈
        /// </summary>
        /// <param name="slaveId">站地址</param>
        /// <param name="start">线圈地址</param>
        /// <param name="value">线圈值</param>
        /// <returns>返回结果</returns>
        public bool PreSetSingleCoil(byte slaveId, ushort start, bool value)
        {
            try
            {
                this.master.WriteSingleCoil(slaveId, start, value);
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("【预置单线圈】失败：" + ex.Message);
            }
        }

        /// <summary>
        /// 预置单寄存器
        /// </summary>
        /// <param name="slaveId">站地址</param>
        /// <param name="start">寄存器地址</param>
        /// <param name="value">字节数组(2个字节)</param>
        /// <returns>返回结果</returns>
        public bool PreSetSingleRegister(byte slaveId, ushort start, byte[] value)
        {
            try
            {
                this.master.WriteSingleRegister(slaveId, start, BitConverter.ToUInt16(value, 0));
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("【预置单寄存器】失败：" + ex.Message);
            }
        }

        /// <summary>
        /// 预置单寄存器
        /// </summary>
        /// <param name="slaveId">站地址</param>
        /// <param name="start">寄存器地址</param>
        /// <param name="value">Short类型</param>
        /// <returns>返回结果</returns>
        public bool PreSetSingleRegister(byte slaveId, ushort start, short value)
        {
            return PreSetSingleRegister(slaveId, start, BitConverter.GetBytes(value).ToArray());
        }

        /// <summary>
        /// 预置单寄存器
        /// </summary>
        /// <param name="slaveId">站地址</param>
        /// <param name="start">寄存器地址</param>
        /// <param name="value">UShort类型</param>
        /// <returns>返回结果</returns>
        public bool PreSetSingleRegister(byte slaveId, ushort start, ushort value)
        {
            return PreSetSingleRegister(slaveId, start, BitConverter.GetBytes(value).ToArray());
        }

        /// <summary>
        /// 预置多线圈
        /// </summary>
        /// <param name="slaveId"></param>
        /// <param name="start"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool PreSetMultiCoils(byte slaveId, ushort start, bool[] value)
        {
            try
            {
                this.master.WriteMultipleCoils(slaveId, start, value);
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("【预置多线圈】失败：" + ex.Message);
            }
        }

        /// <summary>
        /// 预置多寄存器
        /// </summary>
        /// <param name="slaveId"></param>
        /// <param name="start"></param>
        /// <param name="values"></param>
        /// <returns></returns>
        public bool PreSetMultiRegisters(byte slaveId, ushort start, byte[] values)
        {
            if (values == null || values.Length == 0 || values.Length % 2 == 1)
            {
                return false;
            }

            ushort[] data = new ushort[values.Length / 2];
            for (int i = 0; i < values.Length / 2; i++)
            {
                data[i] = BitConverter.ToUInt16(values, i * 2);
            }
            try
            {
                this.master.WriteMultipleRegisters(slaveId, start, data);
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("【预置多寄存器】失败：" + ex.Message);
            }
        }

        #endregion 
    }
}
