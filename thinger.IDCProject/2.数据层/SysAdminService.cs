using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace thinger.IDCProject
{
    public class SysAdminService
    {
        public SysAdmin AdminLogin(SysAdmin admin)
        {
            if (!File.Exists("sysadmin.txt"))
            {
                throw new Exception("用户信息不存在！");
            }
            FileStream fs = new FileStream("sysadmin.txt", FileMode.Open);
            StreamReader sr = new StreamReader(fs);
            string loginId = sr.ReadLine();
            string loginPwd = sr.ReadLine();
            if (loginId == admin.LoginId && loginPwd == admin.LoginPwd)
            {
                admin.AdminName = sr.ReadLine();
                admin.AccountStatus = int.Parse(sr.ReadLine());
            }
            else
            {
                admin = null;
            }
            sr.Close();
            fs.Close();
            return admin;
        }

    }
}
