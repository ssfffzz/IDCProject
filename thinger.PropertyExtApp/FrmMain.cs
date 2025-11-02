using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace thinger.PropertyExtApp
{
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();
        }

        private Equipment equipment = new Equipment();

        private void btnSavePressure_Click(object sender, EventArgs e)
        {
            equipment.Pressure = Convert.ToSingle(txtPressure.Text.Trim());
        }

        private bool isRun = false;
        private void btnStart_Click(object sender, EventArgs e)
        {
            if (isRun)
            {
                basePump1.IsRun = false;
                isRun = false;
                thingerIDCPump1.IsRun = false;
               
            }
            else
            {
                basePump1.IsRun = true;
                isRun = true;
                thingerIDCPump1.IsRun = true;
   
            }
        }
    }
}
