using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace thinger.MyControlLib
{
    public partial class ThingerIDCPump : UserControl
    {
        public ThingerIDCPump()
        {
            InitializeComponent();
        }

        private bool isRun = false;
        [Category("陈雨的牛逼控件"),Description("获取和设置泵的运行状态")]//分类，描述
        public bool IsRun
        {
            get { return isRun; }
            set
            {
                this.isRun = value;
                if (value)
                {
                    this.panel1.BackgroundImage = Properties.Resources.绿色泵光;
                    this.pb.Image = Properties.Resources.绿色泵体;
                }
                else
                {
                    this.panel1.BackgroundImage = Properties.Resources.红色泵光;
                    this.pb.Image = Properties.Resources.红色泵体;
                }
                
            }
        }


    }
}
