using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;

namespace thinger.IDCProject
{
    public class FileHelper
    {
        #region 【1】普通Txt文件单独写入，追加写入，一次性读取

        /// <summary>
        /// 一次性写入单独的文件或在现有文件中追加内容
        /// </summary>
        /// <param name="pathAndfileName">单独的文件名或包含完整路径的文件名</param>
        /// <param name="content">要写入的内容</param>
        /// <param name="isAppend">是否是追加</param>
        public void WriteToTxt(string pathAndfileName, string content, bool isAppend = false)
        {
            FileMode fm = isAppend ? FileMode.Append : FileMode.Create;
            //【1】创建文件流
            FileStream fs = new FileStream(pathAndfileName, fm);
            //【2】创建写入器
            StreamWriter sw = new StreamWriter(fs);
            //【3】以流的方式写入数据
            if (fm is FileMode.Append)
            {
                sw.WriteLine(content);//追加
            }
            else
            {
                sw.Write(content);//一次性写入
            }
            //【4】关闭写入器
            sw.Close();
            //【5】关闭文件流
            fs.Close();
        }
        /// <summary>
        ///一次性读取全部文本文件内容
        /// </summary>
        /// <param name="pathAndfileName">单独的文件名或包含完整路径的文件名</param>
        /// <returns>返回读取的文本内容</returns>
        public string ReadFromTxt(string pathAndfileName)
        {
            if (!File.Exists(pathAndfileName))
            {
                throw new Exception("要读取的文件不存在！请检查路径和文件名是否正确！");
            }
            //【1】创建文件流
            FileStream fs = new FileStream(pathAndfileName, FileMode.Open);
            //【2】创建读取器
            StreamReader sr = new StreamReader(fs);
            //【3】以流的方式读取数据
            string content = sr.ReadToEnd();
            //【4】关闭读取器
            sr.Close();
            //【5】关闭文件流
            fs.Close();
            return content;
        }
        #endregion

        #region 【2】以文件方式序列化与反序列化对象或集合

        /// <summary>
        /// 序列化一个对象或集合到一个文件中
        /// </summary>
        /// <param name="obj">对象或集合</param>
        /// <param name="path">包括文件名的物理路径</param>
        /// <param name="newFile">是否创建一个新的文件</param>
        public void SerializeObject(object obj, string path, bool newFile = false)
        {
            FileMode fm = newFile ? FileMode.CreateNew : FileMode.Create;
            FileStream fs = null;
            try
            {
                fs = new FileStream(path, fm);
                BinaryFormatter bf = new BinaryFormatter();
                bf.Serialize(fs, obj);

            }
            catch (Exception ex)
            {
                throw new Exception("序列化对象出现错误：" + ex.Message);
            }
            finally
            {
                fs.Close();
            }
        }
        /// <summary>
        /// 从一个文件实现反序列化一个对象或集合
        /// </summary>
        /// <typeparam name="T">目标对象类型</typeparam>
        /// <param name="path">文件路径</param>
        /// <returns>返回目标类型的对象</returns>
        public T DeSerializeObject<T>(string path) where T : class
        {
            FileStream fs = null;
            try
            {
                fs = new FileStream(path, FileMode.Open);
                BinaryFormatter bf = new BinaryFormatter();
                return (T)bf.Deserialize(fs);
            }
            catch (Exception ex)
            {
                throw new Exception("反序列化对象出现错误：" + ex.Message);
            }
            finally
            {
                fs.Close();
            }
        }

        #endregion

        #region 【3】将一个对象序列化为字符串或反序列化

        /// <summary>
        /// 将已标记为可序列化的对象转换成字符串
        /// </summary>
        /// <param name="obj">可序列化的对象</param>
        /// <returns>返回一个较长的字符串</returns>
        public string SerializeObjToString(object obj)
        {
            IFormatter formatter = new BinaryFormatter();
            string result = string.Empty;
            using (MemoryStream stream = new MemoryStream())
            {
                formatter.Serialize(stream, obj);
                byte[] bytes = stream.ToArray();
                result = Convert.ToBase64String(bytes);
                stream.Flush();
            }
            return result;
        }
        /// <summary>
        /// 将字符串反序列化成指定类型的对象
        /// </summary>
        /// <param name="strObj">已经被序列化的字符串</param>
        /// <returns></returns>
        public T DeserializeObjFromString<T>(string strObj) where T : class
        {
            IFormatter formatter = new BinaryFormatter();
            byte[] bytes = Convert.FromBase64String(strObj);
            T newObject = null;
            using (Stream stream = new MemoryStream(bytes, 0, bytes.Length))
            {
                newObject = (T)formatter.Deserialize(stream);

            }
            return newObject;
        }

        #endregion

        #region 【4】复制文件、移动文件、删除文件

        /// <summary>
        /// 复制文件
        /// </summary>
        /// <param name="sourceFileName">源文件路径</param>
        /// <param name="destFileName">目的文件路径</param>
        public void CopyFile(string sourceFileName, string destFileName)
        {
            if (File.Exists(destFileName))
            {
                File.Delete(destFileName);//删除文件
            }
            File.Copy(sourceFileName, destFileName); //复制文件
        }
        /// <summary>
        /// 移动文件
        /// </summary>
        /// <param name="sourceFileName">源文件路径</param>
        /// <param name="destFileName">目的文件路径</param>
        public void MoveFile(string sourceFileName, string destFileName)
        {
            if (File.Exists(sourceFileName))//如果当前文件存在则移动
            {
                if (File.Exists(destFileName))
                {
                    File.Delete(destFileName);//删除目的目录中相同的文件
                }
                //移动文件
                File.Move(sourceFileName, destFileName);
            }
        }
        /// <summary>
        /// 删除文件
        /// </summary>
        /// <param name="fileName">文件路径</param>
        public void DeleteFile(string fileName)
        {
            if (File.Exists(fileName))
            {
                File.Delete(fileName);
            }
        }
        #endregion

        #region 【5】获取指定目录文件、所有子目录、创建目录、删除目录和文件

        /// <summary>
        /// 获取指定目录下的所有文件
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public string[] GetFiles(string path)
        {
            return Directory.GetFiles(path);
        }
        /// <summary>
        /// 获取指定目录下的所有子目录
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public string[] GetDirectories(string path)
        {
            return Directory.GetDirectories(path);
        }
        /// <summary>
        /// 创建目录
        /// </summary>
        /// <param name="path"></param>
        public void CreateDirectory(string path)
        {
            Directory.CreateDirectory(path);
        }
        /// <summary>
        /// 删除指定目录下的所有子目录和文件
        /// </summary>
        /// <param name="path"></param>
        public void DeleteFiles(string path)
        {
            DirectoryInfo dir = new DirectoryInfo(path);
            dir.Delete(true);
        }

        #endregion
    }
}
