namespace thinger.PropertyExtApp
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
            this.txtPressure = new System.Windows.Forms.TextBox();
            this.btnSavePressure = new System.Windows.Forms.Button();
            this.btnStart = new System.Windows.Forms.Button();
            this.thingerIDCPump1 = new thinger.MyControlLib.ThingerIDCPump();
            this.basePump1 = new thinger.MyControlLib.basePump();
            this.SuspendLayout();
            // 
            // txtPressure
            // 
            this.txtPressure.Location = new System.Drawing.Point(74, 69);
            this.txtPressure.Name = "txtPressure";
            this.txtPressure.Size = new System.Drawing.Size(100, 21);
            this.txtPressure.TabIndex = 0;
            // 
            // btnSavePressure
            // 
            this.btnSavePressure.Location = new System.Drawing.Point(229, 69);
            this.btnSavePressure.Name = "btnSavePressure";
            this.btnSavePressure.Size = new System.Drawing.Size(75, 23);
            this.btnSavePressure.TabIndex = 1;
            this.btnSavePressure.Text = "保存压力值";
            this.btnSavePressure.UseVisualStyleBackColor = true;
            this.btnSavePressure.Click += new System.EventHandler(this.btnSavePressure_Click);
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(270, 162);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(75, 23);
            this.btnStart.TabIndex = 3;
            this.btnStart.Text = "操作水泵";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // thingerIDCPump1
            // 
            this.thingerIDCPump1.IsRun = false;
            this.thingerIDCPump1.Location = new System.Drawing.Point(401, 140);
            this.thingerIDCPump1.Name = "thingerIDCPump1";
            this.thingerIDCPump1.Size = new System.Drawing.Size(129, 138);
            this.thingerIDCPump1.TabIndex = 4;
            // 
            // basePump1
            // 
            this.basePump1.IsRun = false;
            this.basePump1.Location = new System.Drawing.Point(95, 131);
            this.basePump1.Name = "basePump1";
            this.basePump1.Size = new System.Drawing.Size(119, 95);
            this.basePump1.TabIndex = 2;
            // 
            // FrmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(711, 376);
            this.Controls.Add(this.thingerIDCPump1);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.basePump1);
            this.Controls.Add(this.btnSavePressure);
            this.Controls.Add(this.txtPressure);
            this.Name = "FrmMain";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtPressure;
        private System.Windows.Forms.Button btnSavePressure;
        private MyControlLib.basePump basePump1;
        private System.Windows.Forms.Button btnStart;
        private MyControlLib.ThingerIDCPump thingerIDCPump1;
    }
}

