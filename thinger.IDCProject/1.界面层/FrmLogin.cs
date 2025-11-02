using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace thinger.IDCProject
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private SysAdminService sysAdmin = new SysAdminService();

        private void btnLogin_Click(object sender, EventArgs e)
        {
            //【1】输入验证
            if (this.txtLoginId.Text.Trim().Length == 0 || this.txtLoginPwd.Text.Trim().Length == 0)
            {
                MessageBox.Show("账号和密码必须全部填写", "登录提示");
                return;
            }
            //【2】封装用户信息
            SysAdmin admin = new SysAdmin();
            admin.LoginId = this.txtLoginId.Text.Trim();
            admin.LoginPwd = this.txtLoginPwd.Text.Trim();
            //【3】调用数据访问登录类
            try
            {
                admin = sysAdmin.AdminLogin(admin);
            }
            catch (Exception ex)//如果登录信息不存在则进入异常
            {
                MessageBox.Show(ex.Message, "异常提示");
                return;
            }
            if (admin == null)//null表示账号或密码错误
            {
                MessageBox.Show("账号或密码错误", "登录提示");
                this.txtLoginId.SelectAll();//选中用户输入的账号
            }
            else
            {
                //账号状态=1表示账号正常，其他数字表示账号停用
                if (admin.AccountStatus != 1)
                {
                    MessageBox.Show("账号被冻结，无法使用！", "登录提示");
                }
                else
                {
                    this.Tag = admin;
                    this.DialogResult = DialogResult.OK;
                }


            }

        }
    }
}
