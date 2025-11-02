using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace thinger.IDCProject
{
    public partial class FrmMain : Form
    {
        //配置数据类
        private ConfigDataService configDataService = new ConfigDataService();
        //配置对象保存
        private ConfigData configData = null;
        public FrmMain()
        {
            InitializeComponent();
            this.dgvDataList.AutoGenerateColumns = false;//禁止dgv自动生成列
            this.btnReadData.Enabled = false;
            EnableBtn(false);
            ResetData();
        }

        #region 无边框拖动
        private Point mpoint;
        private void FrmMain_MouseDown(object sender, MouseEventArgs e)
        {
            mpoint = new Point(e.X, e.Y);
        }

        private void FrmMain_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Location = new Point(this.Location.X + e.X - mpoint.X, this.Location.Y + e.Y - mpoint.Y);
            }
        }
        #endregion

        #region 退出系统询问
        private void btnExit_Click(object sender, EventArgs e)
        {
            //注释掉的是第一种写法，第二种写法写在FrmMain_FormClosing这个方法里
            //if (MessageBox.Show("确认关闭系统吗", "关闭确认", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            // {
            this.Close();
            // }
        }
        private void FrmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show("确认关闭系统吗", "关闭确认", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (result == DialogResult.OK)
            {
                //这里面放一些窗体关闭前需要处理的事情
            }
            else
                e.Cancel = true;//撤销关闭

        }


        #endregion

        //项目启动时禁用4个泵的手动启停按钮
        public void EnableBtn(bool isEnable)
        {
            this.btnPump1.Enabled = isEnable;
            this.btnPump2.Enabled = isEnable;
            this.btnPump3.Enabled = isEnable;
            this.btnPump4.Enabled = isEnable;
        }

        public void ResetData()
        {
            //仪表和按钮的显示复位
            this.btnReadData.Tag = "0";
            this.btnReadData.Text = "实时监控";
            this.btnConnect.Text = "连接设备";
            meter1.Value = 0;
            meter2.Value = 0;
            wave1.Value = 0;
            wave2.Value = 0;
            lblTemperature1.Text = "00.0";
            lblHumidity1.Text = "00.0";
            lblTemperature2.Text = "00.0";
            lblHumidity2.Text = "00.0";
            this.dp1.CurrentValue = 0.0f;
            this.dp2.CurrentValue = 0.0f;
            //系统状态复位
            this.lblStatus2.Text = "暂无数据";
            this.lblStatus3.Text = "暂无数据";
            this.thingerLED2.ColorList = new Color[] { Color.Tomato, Color.Lime };
            this.thingerLED3.ColorList = new Color[] { Color.Tomato, Color.Lime };
            //泵的运行状态复位
            this.pump1.IsRun = this.pump2.IsRun = this.pump3.IsRun = this.pump4.IsRun = false;
            this.btnPump1.Checked = this.btnPump2.Checked = this.btnPump3.Checked = this.btnPump4.Checked = false;

        }

        private void btnConfig_Click(object sender, EventArgs e)
        {
            FrmConfig frmConfig = new FrmConfig();
            DialogResult result = frmConfig.ShowDialog();
            if (result == DialogResult.OK)
            {
                this.configData = (ConfigData)frmConfig.Tag;
            }
        }

        private SysAdmin currentAdmin = null;
        private void btnAdminLogin_Click(object sender, EventArgs e)
        {
            FrmLogin frmLogin = new FrmLogin();
            DialogResult result = frmLogin.ShowDialog();
            if (result == DialogResult.OK && frmLogin.Tag != null)
            {
                //显示登录用户名
                this.lblCurrentUser.Text = ((SysAdmin)(frmLogin.Tag)).AdminName;
                this.currentAdmin = ((SysAdmin)(frmLogin.Tag));
            }
        }

        private CommunicationService commService = new CommunicationService();

        //用来表示是否需要同步显示泵的运行状态
        private bool isShowPumpStatus = false;
        private void btnConnect_Click(object sender, EventArgs e)
        {
            this.configData = configDataService.ReadConfigData();
            if (this.btnConnect.Tag == "0")//连接设备
            {
                if (configData != null)
                {
                    try
                    {
                        commService.OpenConnect(configData.PortName, Convert.ToInt32(configData.BaudRate), (Parity)Enum.Parse(typeof(Parity), configData.Parity), configData.DataBits, (StopBits)Enum.Parse(typeof(StopBits), configData.StopBits));
                        //让一个按钮实现连接和关闭
                        this.btnConnect.Tag = "1";
                        this.btnConnect.Text = "断开连接";
                        this.thingerLED1.ColorList = new Color[] { Color.Lime, Color.Tomato };
                        this.lblStatus1.Text = "连接成功";
                        this.btnReadData.Enabled = true;
                        MessageBox.Show("连接设备成功", "连接提示");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("连接设备失败" + ex.Message, "连接提示");
                    }
                }
                else
                {
                    MessageBox.Show("请设置正确的串口参数，再连接设备", "连接提示");
                }
            }
            else
            {
                this.timer1.Stop();// 首先要关闭定时器
                commService.CloseConnect();
                this.btnConnect.Tag = "0";
                this.btnConnect.Text = "连接设备";
                this.thingerLED1.ColorList = new Color[] { Color.Tomato, Color.Lime };
                this.lblStatus1.Text = "未连接";
                this.btnReadData.Enabled = false;
                EnableBtn(false);
                ResetData();
                isShowPumpStatus = false;//复位泵的运行状态
            }
        }

        //字段1：两组机房温湿度数据
        private Dictionary<string, THData> dicData = null;
        //字段2：模拟量压力值数据
        private List<float> dataList = null;
        //字段3：泵的四个状态
        private bool[] pumpStatus = null;
        //字段4：封装压力的集合
        private List<PressureData> pdData = new List<PressureData>();

        //定时器显示和读取数据
        private void timer1_Tick(object sender, EventArgs e)
        {
            this.lblTime.Text = "当前时间" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            try
            {
                //【1】读取两组温湿度数据
                this.dicData = commService.GetData(configData.SlaveId);
                //【2】读取模拟量压力值
                this.dataList = commService.ReadPressureData(configData.SlaveId);
            }
            catch (Exception ex)
            {
                timer1.Stop();//停止定时器
                MessageBox.Show("读取数据错误，请重启软件，错误信息：" + ex.Message, "错误提示");
                ResetData();//各项数据恢复状态
                isShowPumpStatus = false;//复位泵的运行状态
            }
            //【3】显示两组温湿度数据
            if (dicData == null) return;
            this.meter1.Value = dicData["1号机房温湿度"].Temperatuer;
            this.wave1.Value = (int)dicData["1号机房温湿度"].Humidity;
            this.meter2.Value = dicData["2号机房温湿度"].Temperatuer;
            this.wave2.Value = (int)dicData["2号机房温湿度"].Humidity;
            this.lblTemperature1.Text = dicData["1号机房温湿度"].Temperatuer.ToString("F1");
            this.lblHumidity1.Text = dicData["1号机房温湿度"].Humidity.ToString("F1");
            this.lblTemperature2.Text = dicData["2号机房温湿度"].Temperatuer.ToString("F1");
            this.lblHumidity2.Text = dicData["2号机房温湿度"].Humidity.ToString("F1");

            //【4】显示两组压力值
            if (dataList == null)
            {
                return;
            }
            this.dp1.CurrentValue = (float)Math.Round(dataList[0], 1);
            this.dp2.CurrentValue = (float)Math.Round(dataList[1], 1);

            //【5】读取泵的状态
            if (!isShowPumpStatus)
            {
                //读取输出线圈的状态，如果使用多线程，这行代码放到多线程里面
                this.pumpStatus = commService.ReadPumpStauts(configData.SlaveId);
                //判断读到的输出线圈状态是否为空
                if (pumpStatus == null)
                {
                    return;
                }
                //显示泵的运行状态
                if (this.pump1.IsRun != pumpStatus[0])
                {
                    this.pump1.IsRun = btnPump1.Checked = pumpStatus[0];
                }
                if (this.pump2.IsRun != pumpStatus[1])
                {
                    this.pump2.IsRun = btnPump2.Checked = pumpStatus[1];
                }
                if (this.pump3.IsRun != pumpStatus[2])
                {
                    this.pump3.IsRun = btnPump3.Checked = pumpStatus[2];
                }
                if (this.pump4.IsRun != pumpStatus[3])
                {
                    this.pump4.IsRun = btnPump4.Checked = pumpStatus[3];
                }

                //不再实时显示泵的状态，因为这样会导致手动操作出现冲突，也就是有时候手动关闭不了
                isShowPumpStatus = true;

            }
            //【6】判断机房温湿度状态
            if (dicData["1号机房温湿度"].Temperatuer > 35.0 || dicData["1号机房温湿度"].Humidity > 40.0 || dicData["2号机房温湿度"].Temperatuer > 35.0 || dicData["2号机房温湿度"].Humidity > 40.0)
            {
                this.thingerLED2.ColorList = new Color[] { Color.Tomato, Color.Lime };
                this.lblStatus2.Text = "数据异常";
            }
            else
            {
                this.thingerLED2.ColorList = new Color[] { Color.Lime, Color.Tomato };
                this.lblStatus2.Text = "数据正常";
            }
            //【7】判断进出水压力状态
            this.thingerLED3.ColorList = new Color[] { Color.Lime, Color.Tomato };
            this.lblStatus3.Text = "数据正常";
            if (this.dp1.CurrentValue > 15.0 || this.dp2.CurrentValue > 15.0 || this.dp1.CurrentValue < 10.0 || this.dp2.CurrentValue < 10.0)
            {
                this.thingerLED3.ColorList = new Color[] { Color.Tomato, Color.Lime };
                this.lblStatus3.Text = "数据异常";
            }
            //【8】封装并显示右侧dgv数据列表
            //dgv显示列表步骤
            //第一：dgc设置列标题和样式
            //第二：把要显示的数据封装成实体对象，然后把多个对象封装到list集合
            //第三：给dgv绑定属性（3个要点）
            //第四：给dgv设置数据源（能够显示）
            //第五：给dgv行列设置样式

            //思路：没采集一次（1秒）得到一次数据然后封装一个对象
            if (this.pdData.Count == 6)
            {
                this.pdData.Clear();//清除所有元素
            }
            string status = "正常";
            if (this.dp1.CurrentValue >= 15.0 || this.dp2.CurrentValue >= 15.0)
            {
                status = "超限";
            }
            if (this.dp1.CurrentValue <= 10.0 || this.dp2.CurrentValue <= 10.0)
            {
                status = "不足";
            }
            //创建压力数据对象
            PressureData pressureData = new PressureData();
            pressureData.CollectionTime = DateTime.Now.ToString("HH:mm:ss");
            pressureData.PressureIn = Math.Round(dataList[0], 1);
            pressureData.PressureOut = Math.Round(dataList[1], 1);
            pressureData.PressureStatus = status;
            //把对象添加到集合
            this.pdData.Add(pressureData);
            //把数据源添加到dgv
            this.dgvDataList.DataSource = null;//必须清空原有数据源
            this.dgvDataList.DataSource = this.pdData;
        }

        //实时监控按钮
        private void btnReadData_Click(object sender, EventArgs e)
        {
            if (this.btnReadData.Tag.ToString() == "0")
            {
                timer1.Start();
                this.btnReadData.Tag = "1";
                this.btnReadData.Text = "关闭监控";
                EnableBtn(true);
            }
            else
            {
                timer1.Stop();
                EnableBtn(false);
                ResetData();
            }


        }

        private void btnPump1_Click(object sender, EventArgs e)
        {
            try
            {
                bool result = commService.StartOrStop(configData.SlaveId, 0, this.btnPump1.Checked);
                if (result)
                {
                    this.pump1.IsRun = this.btnPump1.Checked;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "错误提示");
            }
        }

        private void btnPump2_Click(object sender, EventArgs e)
        {
            try
            {
                bool result = commService.StartOrStop(configData.SlaveId, 1, this.btnPump2.Checked);
                if (result)
                {
                    this.pump2.IsRun = this.btnPump2.Checked;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "错误提示");
            }
        }

        private void btnPump3_Click(object sender, EventArgs e)
        {
            try
            {
                bool result = commService.StartOrStop(configData.SlaveId, 2, this.btnPump3.Checked);
                if (result)
                {
                    this.pump3.IsRun = this.btnPump3.Checked;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "错误提示");
            }
        }

        private void btnPump4_Click(object sender, EventArgs e)
        {
            try
            {
                bool result = commService.StartOrStop(configData.SlaveId, 3, this.btnPump4.Checked);
                if (result)
                {
                    this.pump4.IsRun = this.btnPump4.Checked;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "错误提示");
            }
        }


    }
}
