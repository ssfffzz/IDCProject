using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace thinger.IDCProject
{
    public partial class FrmConfig : Form
    {
        private ConfigDataService _configDataService = new ConfigDataService();
        public FrmConfig()
        {
            InitializeComponent();

            #region 配置下拉框初始化
            this.cbbParity.Items.AddRange(Enum.GetNames(typeof(Parity)));
            this.cbbParity.SelectedIndex = 0;
            this.cbbStopBits.Items.AddRange(Enum.GetNames(typeof(StopBits)));
            this.cbbStopBits.SelectedIndex = 1;
            string[] baudRate = { "4800", "9600", "105200" };
            this.cbbBaudRate.Items.AddRange(baudRate);
            this.cbbBaudRate.SelectedIndex = 1;
            string[] dataBits = { "8", "7" };
            this.cbbDataBits.Items.AddRange(dataBits);
            this.cbbDataBits.SelectedIndex = 0;
            this.cbbPortNames.Items.AddRange(SerialPort.GetPortNames());
            this.cbbPortNames.SelectedIndex = this.cbbPortNames.Items.Count - 1;
            #endregion

            ReadConfig();
        }

        public void ReadConfig()
        {
            ConfigData configData = _configDataService.ReadConfigData();
            if (configData != null)
            {
                this.txtSlaveId.Text = configData.SlaveId.ToString();
                this.cbbPortNames.Text = configData.PortName;
                this.cbbBaudRate.Text = configData.BaudRate.ToString();
                this.cbbParity.Text = configData.Parity;
                this.cbbDataBits.Text = configData.DataBits.ToString();
                this.cbbStopBits.Text = configData.StopBits;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //【1】站地址转换和校验
            byte slaveId = 0;
            try
            {
                slaveId = Convert.ToByte(this.txtSlaveId.Text.Trim());
            }
            catch (Exception ex)
            {
                MessageBox.Show("站地址必须是1-254之间的整数！错误具体原因" + ex.Message, "错误提示");
                return;
            }
            //【2】创建配置对象，封装配置数据
            ConfigData configData = new ConfigData();
            configData.SlaveId = slaveId;
            configData.PortName = this.cbbPortNames.Text;
            configData.BaudRate = uint.Parse(this.cbbBaudRate.Text);
            configData.Parity = this.cbbParity.Text;
            configData.DataBits = byte.Parse(this.cbbDataBits.Text);
            configData.StopBits = this.cbbStopBits.Text;
            //【3】保存配置
            try
            {
                _configDataService.SaveConfigData(configData);
                MessageBox.Show("配置保存成功", "提示信息");

                this.Tag = configData;//保存新的配置对象，返回给主窗体
                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show("配置保存失败！具体原因" + ex.Message, "错误提示");
            }

        }

   
    }
}
