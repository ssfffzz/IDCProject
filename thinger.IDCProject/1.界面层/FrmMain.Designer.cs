namespace thinger.IDCProject
{
    partial class FrmMain
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMain));
            this.btnConfig = new System.Windows.Forms.Button();
            this.btnConnect = new System.Windows.Forms.Button();
            this.btnReadData = new System.Windows.Forms.Button();
            this.btnAdminLogin = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.lblCurrentUser = new System.Windows.Forms.Label();
            this.lblTime = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.wave1 = new thinger.CommonControlLib.thingerWave();
            this.meter1 = new thinger.CommonControlLib.thingerAnalogMeter();
            this.label7 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblHumidity1 = new System.Windows.Forms.Label();
            this.lblTemperature1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.wave2 = new thinger.CommonControlLib.thingerWave();
            this.meter2 = new thinger.CommonControlLib.thingerAnalogMeter();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.lblHumidity2 = new System.Windows.Forms.Label();
            this.lblTemperature2 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.btnPump4 = new thinger.CommonControlLib.thingerToggleAdvance();
            this.btnPump3 = new thinger.CommonControlLib.thingerToggleAdvance();
            this.btnPump2 = new thinger.CommonControlLib.thingerToggleAdvance();
            this.btnPump1 = new thinger.CommonControlLib.thingerToggleAdvance();
            this.pump4 = new thinger.MyControlLib.ThingerIDCPump();
            this.pump3 = new thinger.MyControlLib.ThingerIDCPump();
            this.pump2 = new thinger.MyControlLib.ThingerIDCPump();
            this.pump1 = new thinger.MyControlLib.ThingerIDCPump();
            this.dp2 = new thinger.CommonControlLib.thingerDialPlate();
            this.dp1 = new thinger.CommonControlLib.thingerDialPlate();
            this.thingerControlBase1 = new thinger.CommonControlLib.thingerControlBase();
            this.panel5 = new System.Windows.Forms.Panel();
            this.dgvDataList = new System.Windows.Forms.DataGridView();
            this.CollectionTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PressureIn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PressureOut = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PressureStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel4 = new System.Windows.Forms.Panel();
            this.thingerLED3 = new thinger.CommonControlLib.thingerLED();
            this.thingerLED2 = new thinger.CommonControlLib.thingerLED();
            this.thingerLED1 = new thinger.CommonControlLib.thingerLED();
            this.lblStatus3 = new System.Windows.Forms.Label();
            this.lblStatus2 = new System.Windows.Forms.Label();
            this.lblStatus1 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDataList)).BeginInit();
            this.panel4.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnConfig
            // 
            this.btnConfig.BackColor = System.Drawing.Color.Transparent;
            this.btnConfig.BackgroundImage = global::thinger.IDCProject.Properties.Resources.S04按钮左侧;
            this.btnConfig.FlatAppearance.BorderSize = 0;
            this.btnConfig.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfig.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnConfig.ForeColor = System.Drawing.Color.White;
            this.btnConfig.Location = new System.Drawing.Point(80, 57);
            this.btnConfig.Name = "btnConfig";
            this.btnConfig.Size = new System.Drawing.Size(102, 28);
            this.btnConfig.TabIndex = 0;
            this.btnConfig.Text = "通信配置";
            this.btnConfig.UseVisualStyleBackColor = false;
            this.btnConfig.Click += new System.EventHandler(this.btnConfig_Click);
            // 
            // btnConnect
            // 
            this.btnConnect.BackColor = System.Drawing.Color.Transparent;
            this.btnConnect.BackgroundImage = global::thinger.IDCProject.Properties.Resources.S04按钮左侧;
            this.btnConnect.FlatAppearance.BorderSize = 0;
            this.btnConnect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConnect.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnConnect.ForeColor = System.Drawing.Color.White;
            this.btnConnect.Location = new System.Drawing.Point(188, 57);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(102, 28);
            this.btnConnect.TabIndex = 0;
            this.btnConnect.Tag = "0";
            this.btnConnect.Text = "断开设备";
            this.btnConnect.UseVisualStyleBackColor = false;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            // 
            // btnReadData
            // 
            this.btnReadData.BackColor = System.Drawing.Color.Transparent;
            this.btnReadData.BackgroundImage = global::thinger.IDCProject.Properties.Resources.S05按钮右侧;
            this.btnReadData.FlatAppearance.BorderSize = 0;
            this.btnReadData.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReadData.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnReadData.ForeColor = System.Drawing.Color.White;
            this.btnReadData.Location = new System.Drawing.Point(984, 57);
            this.btnReadData.Name = "btnReadData";
            this.btnReadData.Size = new System.Drawing.Size(102, 28);
            this.btnReadData.TabIndex = 0;
            this.btnReadData.Text = "关闭监控";
            this.btnReadData.UseVisualStyleBackColor = false;
            this.btnReadData.Click += new System.EventHandler(this.btnReadData_Click);
            // 
            // btnAdminLogin
            // 
            this.btnAdminLogin.BackColor = System.Drawing.Color.Transparent;
            this.btnAdminLogin.BackgroundImage = global::thinger.IDCProject.Properties.Resources.S05按钮右侧;
            this.btnAdminLogin.FlatAppearance.BorderSize = 0;
            this.btnAdminLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdminLogin.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnAdminLogin.ForeColor = System.Drawing.Color.White;
            this.btnAdminLogin.Location = new System.Drawing.Point(1092, 57);
            this.btnAdminLogin.Name = "btnAdminLogin";
            this.btnAdminLogin.Size = new System.Drawing.Size(102, 28);
            this.btnAdminLogin.TabIndex = 0;
            this.btnAdminLogin.Text = "用户登录";
            this.btnAdminLogin.UseVisualStyleBackColor = false;
            this.btnAdminLogin.Click += new System.EventHandler(this.btnAdminLogin_Click);
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.Transparent;
            this.btnExit.BackgroundImage = global::thinger.IDCProject.Properties.Resources.S06关闭;
            this.btnExit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnExit.FlatAppearance.BorderSize = 0;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnExit.ForeColor = System.Drawing.Color.White;
            this.btnExit.Location = new System.Drawing.Point(1204, 57);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(62, 28);
            this.btnExit.TabIndex = 0;
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label2.Image = global::thinger.IDCProject.Properties.Resources.S07当前用户;
            this.label2.Location = new System.Drawing.Point(977, 115);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(92, 21);
            this.label2.TabIndex = 1;
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblCurrentUser
            // 
            this.lblCurrentUser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblCurrentUser.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblCurrentUser.Location = new System.Drawing.Point(1076, 115);
            this.lblCurrentUser.Name = "lblCurrentUser";
            this.lblCurrentUser.Size = new System.Drawing.Size(100, 23);
            this.lblCurrentUser.TabIndex = 2;
            this.lblCurrentUser.Text = "未登录";
            this.lblCurrentUser.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTime
            // 
            this.lblTime.BackColor = System.Drawing.Color.Transparent;
            this.lblTime.Font = new System.Drawing.Font("DigifaceWide", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.lblTime.Location = new System.Drawing.Point(41, 112);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(255, 23);
            this.lblTime.TabIndex = 1;
            this.lblTime.Text = "21:02:22";
            this.lblTime.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Transparent;
            this.panel1.BackgroundImage = global::thinger.IDCProject.Properties.Resources.S08机房温湿度;
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.panel1.Controls.Add(this.wave1);
            this.panel1.Controls.Add(this.meter1);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.lblHumidity1);
            this.panel1.Controls.Add(this.lblTemperature1);
            this.panel1.Location = new System.Drawing.Point(41, 156);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(255, 255);
            this.panel1.TabIndex = 3;
            // 
            // wave1
            // 
            this.wave1.BackColor = System.Drawing.Color.Turquoise;
            this.wave1.ConerRadius = 10;
            this.wave1.FillColor = System.Drawing.Color.Transparent;
            this.wave1.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.wave1.ForeColor = System.Drawing.Color.Black;
            this.wave1.IsRadius = true;
            this.wave1.IsRectangle = true;
            this.wave1.IsShowRect = true;
            this.wave1.Location = new System.Drawing.Point(163, 61);
            this.wave1.MaxValue = 100;
            this.wave1.Name = "wave1";
            this.wave1.RectColor = System.Drawing.Color.Cyan;
            this.wave1.RectWidth = 4;
            this.wave1.Size = new System.Drawing.Size(61, 109);
            this.wave1.TabIndex = 2;
            this.wave1.Value = 0;
            this.wave1.ValueColor = System.Drawing.Color.Magenta;
            // 
            // meter1
            // 
            this.meter1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(25)))), ((int)(((byte)(41)))));
            this.meter1.BodyColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.meter1.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.meter1.Location = new System.Drawing.Point(24, 58);
            this.meter1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.meter1.MaxValue = 100D;
            this.meter1.MinValue = 0D;
            this.meter1.Name = "meter1";
            this.meter1.NeedleColor = System.Drawing.Color.Yellow;
            this.meter1.Renderer = null;
            this.meter1.ScaleColor = System.Drawing.Color.White;
            this.meter1.ScaleDivisions = 5;
            this.meter1.ScaleSubDivisions = 5;
            this.meter1.Size = new System.Drawing.Size(120, 120);
            this.meter1.TabIndex = 0;
            this.meter1.Value = 0D;
            this.meter1.ViewGlass = false;
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("宋体", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.label7.Location = new System.Drawing.Point(217, 196);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(29, 23);
            this.label7.TabIndex = 1;
            this.label7.Text = "%";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("宋体", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.label5.Location = new System.Drawing.Point(94, 196);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(29, 23);
            this.label5.TabIndex = 1;
            this.label5.Text = "℃";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblHumidity1
            // 
            this.lblHumidity1.BackColor = System.Drawing.Color.Transparent;
            this.lblHumidity1.Font = new System.Drawing.Font("DigifaceWide", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHumidity1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.lblHumidity1.Location = new System.Drawing.Point(143, 195);
            this.lblHumidity1.Name = "lblHumidity1";
            this.lblHumidity1.Size = new System.Drawing.Size(72, 23);
            this.lblHumidity1.TabIndex = 1;
            this.lblHumidity1.Text = "00.0";
            this.lblHumidity1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTemperature1
            // 
            this.lblTemperature1.BackColor = System.Drawing.Color.Transparent;
            this.lblTemperature1.Font = new System.Drawing.Font("DigifaceWide", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTemperature1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.lblTemperature1.Location = new System.Drawing.Point(20, 195);
            this.lblTemperature1.Name = "lblTemperature1";
            this.lblTemperature1.Size = new System.Drawing.Size(72, 23);
            this.lblTemperature1.TabIndex = 1;
            this.lblTemperature1.Text = "00.0";
            this.lblTemperature1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Transparent;
            this.panel2.BackgroundImage = global::thinger.IDCProject.Properties.Resources.S09机房温湿度;
            this.panel2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.panel2.Controls.Add(this.wave2);
            this.panel2.Controls.Add(this.meter2);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Controls.Add(this.label9);
            this.panel2.Controls.Add(this.lblHumidity2);
            this.panel2.Controls.Add(this.lblTemperature2);
            this.panel2.Location = new System.Drawing.Point(41, 446);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(249, 237);
            this.panel2.TabIndex = 3;
            // 
            // wave2
            // 
            this.wave2.BackColor = System.Drawing.Color.Turquoise;
            this.wave2.ConerRadius = 10;
            this.wave2.FillColor = System.Drawing.Color.Transparent;
            this.wave2.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.wave2.ForeColor = System.Drawing.Color.Black;
            this.wave2.IsRadius = true;
            this.wave2.IsRectangle = true;
            this.wave2.IsShowRect = true;
            this.wave2.Location = new System.Drawing.Point(163, 61);
            this.wave2.MaxValue = 100;
            this.wave2.Name = "wave2";
            this.wave2.RectColor = System.Drawing.Color.Cyan;
            this.wave2.RectWidth = 4;
            this.wave2.Size = new System.Drawing.Size(61, 109);
            this.wave2.TabIndex = 2;
            this.wave2.Value = 0;
            this.wave2.ValueColor = System.Drawing.Color.Magenta;
            // 
            // meter2
            // 
            this.meter2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(25)))), ((int)(((byte)(41)))));
            this.meter2.BodyColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.meter2.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.meter2.Location = new System.Drawing.Point(24, 58);
            this.meter2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.meter2.MaxValue = 100D;
            this.meter2.MinValue = 0D;
            this.meter2.Name = "meter2";
            this.meter2.NeedleColor = System.Drawing.Color.Yellow;
            this.meter2.Renderer = null;
            this.meter2.ScaleColor = System.Drawing.Color.White;
            this.meter2.ScaleDivisions = 5;
            this.meter2.ScaleSubDivisions = 5;
            this.meter2.Size = new System.Drawing.Size(120, 120);
            this.meter2.TabIndex = 0;
            this.meter2.Value = 0D;
            this.meter2.ViewGlass = false;
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Font = new System.Drawing.Font("宋体", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.label8.Location = new System.Drawing.Point(217, 196);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(29, 23);
            this.label8.TabIndex = 1;
            this.label8.Text = "%";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label9
            // 
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Font = new System.Drawing.Font("宋体", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.label9.Location = new System.Drawing.Point(94, 196);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(29, 23);
            this.label9.TabIndex = 1;
            this.label9.Text = "℃";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblHumidity2
            // 
            this.lblHumidity2.BackColor = System.Drawing.Color.Transparent;
            this.lblHumidity2.Font = new System.Drawing.Font("DigifaceWide", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHumidity2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.lblHumidity2.Location = new System.Drawing.Point(143, 195);
            this.lblHumidity2.Name = "lblHumidity2";
            this.lblHumidity2.Size = new System.Drawing.Size(72, 23);
            this.lblHumidity2.TabIndex = 1;
            this.lblHumidity2.Text = "00.0";
            this.lblHumidity2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTemperature2
            // 
            this.lblTemperature2.BackColor = System.Drawing.Color.Transparent;
            this.lblTemperature2.Font = new System.Drawing.Font("DigifaceWide", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTemperature2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.lblTemperature2.Location = new System.Drawing.Point(20, 195);
            this.lblTemperature2.Name = "lblTemperature2";
            this.lblTemperature2.Size = new System.Drawing.Size(72, 23);
            this.lblTemperature2.TabIndex = 1;
            this.lblTemperature2.Text = "00.0";
            this.lblTemperature2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Transparent;
            this.panel3.BackgroundImage = global::thinger.IDCProject.Properties.Resources.S10中间主体;
            this.panel3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.panel3.Controls.Add(this.btnPump4);
            this.panel3.Controls.Add(this.btnPump3);
            this.panel3.Controls.Add(this.btnPump2);
            this.panel3.Controls.Add(this.btnPump1);
            this.panel3.Controls.Add(this.pump4);
            this.panel3.Controls.Add(this.pump3);
            this.panel3.Controls.Add(this.pump2);
            this.panel3.Controls.Add(this.pump1);
            this.panel3.Controls.Add(this.dp2);
            this.panel3.Controls.Add(this.dp1);
            this.panel3.Controls.Add(this.thingerControlBase1);
            this.panel3.Location = new System.Drawing.Point(313, 156);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(661, 495);
            this.panel3.TabIndex = 4;
            // 
            // btnPump4
            // 
            this.btnPump4.Checked = false;
            this.btnPump4.FalseColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnPump4.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnPump4.Location = new System.Drawing.Point(507, 449);
            this.btnPump4.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnPump4.Name = "btnPump4";
            this.btnPump4.Size = new System.Drawing.Size(65, 30);
            this.btnPump4.SwitchType = thinger.CommonControlLib.SwitchType.Quadrilateral;
            this.btnPump4.TabIndex = 3;
            this.btnPump4.Texts = null;
            this.btnPump4.TrueColor = System.Drawing.Color.Lime;
            this.btnPump4.Click += new System.EventHandler(this.btnPump4_Click);
            // 
            // btnPump3
            // 
            this.btnPump3.Checked = false;
            this.btnPump3.FalseColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnPump3.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnPump3.Location = new System.Drawing.Point(372, 449);
            this.btnPump3.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnPump3.Name = "btnPump3";
            this.btnPump3.Size = new System.Drawing.Size(65, 30);
            this.btnPump3.SwitchType = thinger.CommonControlLib.SwitchType.Quadrilateral;
            this.btnPump3.TabIndex = 3;
            this.btnPump3.Texts = null;
            this.btnPump3.TrueColor = System.Drawing.Color.Lime;
            this.btnPump3.Click += new System.EventHandler(this.btnPump3_Click);
            // 
            // btnPump2
            // 
            this.btnPump2.Checked = false;
            this.btnPump2.FalseColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnPump2.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnPump2.Location = new System.Drawing.Point(237, 449);
            this.btnPump2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnPump2.Name = "btnPump2";
            this.btnPump2.Size = new System.Drawing.Size(65, 30);
            this.btnPump2.SwitchType = thinger.CommonControlLib.SwitchType.Quadrilateral;
            this.btnPump2.TabIndex = 3;
            this.btnPump2.Texts = null;
            this.btnPump2.TrueColor = System.Drawing.Color.Lime;
            this.btnPump2.Click += new System.EventHandler(this.btnPump2_Click);
            // 
            // btnPump1
            // 
            this.btnPump1.Checked = false;
            this.btnPump1.FalseColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnPump1.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnPump1.Location = new System.Drawing.Point(102, 449);
            this.btnPump1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnPump1.Name = "btnPump1";
            this.btnPump1.Size = new System.Drawing.Size(65, 30);
            this.btnPump1.SwitchType = thinger.CommonControlLib.SwitchType.Quadrilateral;
            this.btnPump1.TabIndex = 3;
            this.btnPump1.Texts = null;
            this.btnPump1.TrueColor = System.Drawing.Color.Lime;
            this.btnPump1.Click += new System.EventHandler(this.btnPump1_Click);
            // 
            // pump4
            // 
            this.pump4.IsRun = false;
            this.pump4.Location = new System.Drawing.Point(477, 322);
            this.pump4.Name = "pump4";
            this.pump4.Size = new System.Drawing.Size(129, 138);
            this.pump4.TabIndex = 2;
            // 
            // pump3
            // 
            this.pump3.IsRun = false;
            this.pump3.Location = new System.Drawing.Point(342, 322);
            this.pump3.Name = "pump3";
            this.pump3.Size = new System.Drawing.Size(129, 138);
            this.pump3.TabIndex = 2;
            // 
            // pump2
            // 
            this.pump2.IsRun = false;
            this.pump2.Location = new System.Drawing.Point(207, 322);
            this.pump2.Name = "pump2";
            this.pump2.Size = new System.Drawing.Size(129, 138);
            this.pump2.TabIndex = 2;
            // 
            // pump1
            // 
            this.pump1.IsRun = false;
            this.pump1.Location = new System.Drawing.Point(72, 322);
            this.pump1.Name = "pump1";
            this.pump1.Size = new System.Drawing.Size(129, 138);
            this.pump1.TabIndex = 2;
            // 
            // dp2
            // 
            this.dp2.BackColor = System.Drawing.Color.Transparent;
            this.dp2.CurrentValue = 0F;
            this.dp2.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.dp2.InScale = 0.5F;
            this.dp2.InThickness = 12;
            this.dp2.LeftAngle = 120F;
            this.dp2.LeftColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.dp2.Location = new System.Drawing.Point(234, 183);
            this.dp2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dp2.Name = "dp2";
            this.dp2.OutThickness = 8;
            this.dp2.Range = 30F;
            this.dp2.RightColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.dp2.ScaleFont = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.dp2.ShowFont = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold);
            this.dp2.Size = new System.Drawing.Size(190, 112);
            this.dp2.TabIndex = 1;
            this.dp2.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(187)))), ((int)(((byte)(187)))));
            this.dp2.TextScale = 0.8F;
            this.dp2.TextShow = true;
            this.dp2.TextShowColor = System.Drawing.Color.Yellow;
            this.dp2.TextshowScale = 0.7F;
            // 
            // dp1
            // 
            this.dp1.BackColor = System.Drawing.Color.Transparent;
            this.dp1.CurrentValue = 0F;
            this.dp1.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.dp1.InScale = 0.5F;
            this.dp1.InThickness = 12;
            this.dp1.LeftAngle = 120F;
            this.dp1.LeftColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.dp1.Location = new System.Drawing.Point(234, 45);
            this.dp1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dp1.Name = "dp1";
            this.dp1.OutThickness = 8;
            this.dp1.Range = 30F;
            this.dp1.RightColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.dp1.ScaleFont = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.dp1.ShowFont = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold);
            this.dp1.Size = new System.Drawing.Size(190, 112);
            this.dp1.TabIndex = 1;
            this.dp1.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(187)))), ((int)(((byte)(187)))));
            this.dp1.TextScale = 0.8F;
            this.dp1.TextShow = true;
            this.dp1.TextShowColor = System.Drawing.Color.Yellow;
            this.dp1.TextshowScale = 0.7F;
            // 
            // thingerControlBase1
            // 
            this.thingerControlBase1.ConerRadius = 24;
            this.thingerControlBase1.FillColor = System.Drawing.Color.Transparent;
            this.thingerControlBase1.IsRadius = false;
            this.thingerControlBase1.IsShowRect = false;
            this.thingerControlBase1.Location = new System.Drawing.Point(476, 62);
            this.thingerControlBase1.Name = "thingerControlBase1";
            this.thingerControlBase1.RectColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.thingerControlBase1.RectWidth = 1;
            this.thingerControlBase1.Size = new System.Drawing.Size(150, 150);
            this.thingerControlBase1.TabIndex = 0;
            // 
            // panel5
            // 
            this.panel5.BackColor = System.Drawing.Color.Transparent;
            this.panel5.BackgroundImage = global::thinger.IDCProject.Properties.Resources.S14压力采集;
            this.panel5.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.panel5.Controls.Add(this.dgvDataList);
            this.panel5.Location = new System.Drawing.Point(994, 156);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(262, 295);
            this.panel5.TabIndex = 6;
            // 
            // dgvDataList
            // 
            this.dgvDataList.AllowUserToAddRows = false;
            this.dgvDataList.AllowUserToDeleteRows = false;
            this.dgvDataList.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(23)))), ((int)(((byte)(38)))));
            this.dgvDataList.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(24)))), ((int)(((byte)(40)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(238)))), ((int)(((byte)(220)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvDataList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvDataList.ColumnHeadersHeight = 30;
            this.dgvDataList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.CollectionTime,
            this.PressureIn,
            this.PressureOut,
            this.PressureStatus});
            this.dgvDataList.EnableHeadersVisualStyles = false;
            this.dgvDataList.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvDataList.Location = new System.Drawing.Point(14, 52);
            this.dgvDataList.Name = "dgvDataList";
            this.dgvDataList.ReadOnly = true;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvDataList.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvDataList.RowHeadersVisible = false;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.Teal;
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.PaleTurquoise;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Black;
            this.dgvDataList.RowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvDataList.RowTemplate.Height = 30;
            this.dgvDataList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDataList.Size = new System.Drawing.Size(240, 216);
            this.dgvDataList.TabIndex = 0;
            // 
            // CollectionTime
            // 
            this.CollectionTime.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.CollectionTime.DataPropertyName = "CollectionTime";
            this.CollectionTime.HeaderText = "采集时间";
            this.CollectionTime.Name = "CollectionTime";
            this.CollectionTime.ReadOnly = true;
            this.CollectionTime.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // PressureIn
            // 
            this.PressureIn.DataPropertyName = "PressureIn";
            this.PressureIn.HeaderText = "进水压";
            this.PressureIn.Name = "PressureIn";
            this.PressureIn.ReadOnly = true;
            this.PressureIn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.PressureIn.Width = 60;
            // 
            // PressureOut
            // 
            this.PressureOut.DataPropertyName = "PressureOut";
            this.PressureOut.HeaderText = "出水压";
            this.PressureOut.Name = "PressureOut";
            this.PressureOut.ReadOnly = true;
            this.PressureOut.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.PressureOut.Width = 60;
            // 
            // PressureStatus
            // 
            this.PressureStatus.DataPropertyName = "PressureStatus";
            this.PressureStatus.HeaderText = "状态";
            this.PressureStatus.Name = "PressureStatus";
            this.PressureStatus.ReadOnly = true;
            this.PressureStatus.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.PressureStatus.Width = 40;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.Transparent;
            this.panel4.BackgroundImage = global::thinger.IDCProject.Properties.Resources.S15系统状态;
            this.panel4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.panel4.Controls.Add(this.thingerLED3);
            this.panel4.Controls.Add(this.thingerLED2);
            this.panel4.Controls.Add(this.thingerLED1);
            this.panel4.Controls.Add(this.lblStatus3);
            this.panel4.Controls.Add(this.lblStatus2);
            this.panel4.Controls.Add(this.lblStatus1);
            this.panel4.Controls.Add(this.label16);
            this.panel4.Controls.Add(this.label14);
            this.panel4.Controls.Add(this.label12);
            this.panel4.Location = new System.Drawing.Point(994, 461);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(262, 222);
            this.panel4.TabIndex = 6;
            // 
            // thingerLED3
            // 
            this.thingerLED3.BackColor = System.Drawing.Color.Black;
            this.thingerLED3.BorderWidth = 5;
            this.thingerLED3.CenterColor = System.Drawing.Color.White;
            this.thingerLED3.ColorList = new System.Drawing.Color[] {
        System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(77)))), ((int)(((byte)(59))))),
        System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))))};
            this.thingerLED3.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.thingerLED3.GapWidth = 5;
            this.thingerLED3.IsBlink = false;
            this.thingerLED3.IsBorder = true;
            this.thingerLED3.IsHighLight = true;
            this.thingerLED3.LedState = 0;
            this.thingerLED3.Location = new System.Drawing.Point(114, 145);
            this.thingerLED3.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.thingerLED3.Name = "thingerLED3";
            this.thingerLED3.Size = new System.Drawing.Size(35, 35);
            this.thingerLED3.TabIndex = 1;
            this.thingerLED3.TwinkleSpeed = 200;
            // 
            // thingerLED2
            // 
            this.thingerLED2.BackColor = System.Drawing.Color.Black;
            this.thingerLED2.BorderWidth = 5;
            this.thingerLED2.CenterColor = System.Drawing.Color.White;
            this.thingerLED2.ColorList = new System.Drawing.Color[] {
        System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(77)))), ((int)(((byte)(59))))),
        System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))))};
            this.thingerLED2.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.thingerLED2.GapWidth = 5;
            this.thingerLED2.IsBlink = false;
            this.thingerLED2.IsBorder = true;
            this.thingerLED2.IsHighLight = false;
            this.thingerLED2.LedState = 0;
            this.thingerLED2.Location = new System.Drawing.Point(114, 102);
            this.thingerLED2.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.thingerLED2.Name = "thingerLED2";
            this.thingerLED2.Size = new System.Drawing.Size(35, 35);
            this.thingerLED2.TabIndex = 1;
            this.thingerLED2.TwinkleSpeed = 200;
            // 
            // thingerLED1
            // 
            this.thingerLED1.BackColor = System.Drawing.Color.Black;
            this.thingerLED1.BorderWidth = 5;
            this.thingerLED1.CenterColor = System.Drawing.Color.White;
            this.thingerLED1.ColorList = new System.Drawing.Color[] {
        System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(77)))), ((int)(((byte)(59))))),
        System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))))};
            this.thingerLED1.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.thingerLED1.GapWidth = 5;
            this.thingerLED1.IsBlink = false;
            this.thingerLED1.IsBorder = true;
            this.thingerLED1.IsHighLight = false;
            this.thingerLED1.LedState = 0;
            this.thingerLED1.Location = new System.Drawing.Point(114, 60);
            this.thingerLED1.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.thingerLED1.Name = "thingerLED1";
            this.thingerLED1.Size = new System.Drawing.Size(35, 35);
            this.thingerLED1.TabIndex = 1;
            this.thingerLED1.TwinkleSpeed = 200;
            // 
            // lblStatus3
            // 
            this.lblStatus3.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblStatus3.ForeColor = System.Drawing.Color.White;
            this.lblStatus3.Location = new System.Drawing.Point(157, 151);
            this.lblStatus3.Name = "lblStatus3";
            this.lblStatus3.Size = new System.Drawing.Size(80, 23);
            this.lblStatus3.TabIndex = 0;
            this.lblStatus3.Text = "暂无数据";
            this.lblStatus3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblStatus2
            // 
            this.lblStatus2.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblStatus2.ForeColor = System.Drawing.Color.White;
            this.lblStatus2.Location = new System.Drawing.Point(157, 108);
            this.lblStatus2.Name = "lblStatus2";
            this.lblStatus2.Size = new System.Drawing.Size(80, 23);
            this.lblStatus2.TabIndex = 0;
            this.lblStatus2.Text = "暂无数据";
            this.lblStatus2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblStatus1
            // 
            this.lblStatus1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblStatus1.ForeColor = System.Drawing.Color.White;
            this.lblStatus1.Location = new System.Drawing.Point(157, 66);
            this.lblStatus1.Name = "lblStatus1";
            this.lblStatus1.Size = new System.Drawing.Size(80, 23);
            this.lblStatus1.TabIndex = 0;
            this.lblStatus1.Text = "未连接";
            this.lblStatus1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label16
            // 
            this.label16.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label16.ForeColor = System.Drawing.Color.White;
            this.label16.Location = new System.Drawing.Point(3, 151);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(105, 23);
            this.label16.TabIndex = 0;
            this.label16.Text = "进出水压力:";
            this.label16.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label14
            // 
            this.label14.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label14.ForeColor = System.Drawing.Color.White;
            this.label14.Location = new System.Drawing.Point(3, 108);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(105, 23);
            this.label14.TabIndex = 0;
            this.label14.Text = "机房温湿度:";
            this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label12
            // 
            this.label12.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label12.ForeColor = System.Drawing.Color.White;
            this.label12.Location = new System.Drawing.Point(28, 66);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(80, 23);
            this.label12.TabIndex = 0;
            this.label12.Text = "串口连接:";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // FrmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::thinger.IDCProject.Properties.Resources.S00整体背景;
            this.ClientSize = new System.Drawing.Size(1280, 768);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.panel5);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lblCurrentUser);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblTime);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnAdminLogin);
            this.Controls.Add(this.btnReadData);
            this.Controls.Add(this.btnConnect);
            this.Controls.Add(this.btnConfig);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FrmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "IDC数据采集看板智能化平台";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FrmMain_FormClosing);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.FrmMain_MouseDown);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.FrmMain_MouseMove);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDataList)).EndInit();
            this.panel4.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnConfig;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Button btnReadData;
        private System.Windows.Forms.Button btnAdminLogin;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblCurrentUser;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.Panel panel1;
        private CommonControlLib.thingerAnalogMeter meter1;
        private CommonControlLib.thingerWave wave1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblHumidity1;
        private System.Windows.Forms.Label lblTemperature1;
        private System.Windows.Forms.Panel panel2;
        private CommonControlLib.thingerWave wave2;
        private CommonControlLib.thingerAnalogMeter meter2;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label lblHumidity2;
        private System.Windows.Forms.Label lblTemperature2;
        private System.Windows.Forms.Panel panel3;
        private CommonControlLib.thingerDialPlate dp2;
        private CommonControlLib.thingerDialPlate dp1;
        private CommonControlLib.thingerControlBase thingerControlBase1;
        private CommonControlLib.thingerToggleAdvance btnPump4;
        private CommonControlLib.thingerToggleAdvance btnPump3;
        private CommonControlLib.thingerToggleAdvance btnPump2;
        private CommonControlLib.thingerToggleAdvance btnPump1;
        private MyControlLib.ThingerIDCPump pump4;
        private MyControlLib.ThingerIDCPump pump3;
        private MyControlLib.ThingerIDCPump pump2;
        private MyControlLib.ThingerIDCPump pump1;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.DataGridView dgvDataList;
        private System.Windows.Forms.Panel panel4;
        private CommonControlLib.thingerLED thingerLED3;
        private CommonControlLib.thingerLED thingerLED2;
        private CommonControlLib.thingerLED thingerLED1;
        private System.Windows.Forms.Label lblStatus3;
        private System.Windows.Forms.Label lblStatus2;
        private System.Windows.Forms.Label lblStatus1;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.DataGridViewTextBoxColumn CollectionTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn PressureIn;
        private System.Windows.Forms.DataGridViewTextBoxColumn PressureOut;
        private System.Windows.Forms.DataGridViewTextBoxColumn PressureStatus;
    }
}

