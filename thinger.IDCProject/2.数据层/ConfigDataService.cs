using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace thinger.IDCProject
{
    public class ConfigDataService
    {
        FileHelper fileHelper = new FileHelper();

        /// <summary>
        /// 配置对象序列化保存
        /// </summary>
        /// <param name="config"></param>
        public void SaveConfigData(ConfigData config)
        {
            fileHelper.SerializeObject(config, "thingerConfig.obj");
        }
        /// <summary>
        /// 配置对象反序列化读取
        /// </summary>
        /// <returns></returns>
        public ConfigData ReadConfigData()
        {
            if (File.Exists("thingerConfig.obj"))
            {
                ConfigData configData = fileHelper.DeSerializeObject<ConfigData>("thingerConfig.obj");
                return configData;
            }
            else
                return null;


        }
    }
}

