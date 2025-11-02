using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace thinger.PropertyExtApp
{
    public class Equipment
    {
        public byte SlaveId { get; set; }

        private float pressure;
        public float Pressure
        {
            get { return pressure; }
            set
            {
                //读取配置
                FileStream fs = new FileStream("config.txt", FileMode.OpenOrCreate);
                StreamReader reader = new StreamReader(fs);
                string min = reader.ReadLine();
                string max = reader.ReadLine();
                reader.Close();
                fs.Close();
                //类型转换
                float pmin = float.Parse(min);
                float pmax = float.Parse(max);
                //判断比较
                if (value > pmin && value < pmax)
                {
                    this.pressure = value;
                    MessageBox.Show("保存成功", "保存提示");
                }
                else
                {
                    MessageBox.Show($"压力值必须在{pmin}-{pmax}之间", "错误提示");
                }



            }

        }
    }
}
