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
    public partial class basePump : UserControl
    {
        public basePump()
        {
            InitializeComponent();
        }

        private bool isRun = false;

        [Category("陈雨的牛逼plus库"),Description("描述泵的运行状态")]
        public bool IsRun
        {
            get { return isRun; }
            set
            {
                this.isRun = value;
                if (value)
                {
                    this.pb.Image = Properties.Resources.微型泵1;
                }
                else
                    this.pb.Image = Properties.Resources.微型泵0;
            }
        }

    }
}
