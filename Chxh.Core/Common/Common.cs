using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Net;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace Chxh.Core
{
    public static class Common
    {
        public static int ConvertToInt(object s, int defaultValue = 0)
        {
            try
            {
                return Convert.ToInt32(s);
            }
            catch
            {
                return defaultValue;
            }
        }
        public static long ConvertToLong(object s, long defaultValue = 0)
        {
            try
            {
                if (s == null)
                {
                    return defaultValue;
                }

                return Convert.ToInt64(s);
            }
            catch
            {
                return defaultValue;
            }
        }
        public static decimal ConvertToDecimal(object s, decimal defaultValue = 0)
        {
            try
            {
                return Convert.ToDecimal(s);
            }
            catch
            {
                return defaultValue;
            }
        }

        public static double ConvertToDouble(object s, double defaultValue = 0)
        {
            try
            {
                return (double)Convert.ToDecimal(s);
            }
            catch
            {
                return defaultValue;
            }
        }

        public static string ConvertToString(object s, string defaultValue = "")
        {
            try
            {
                return s.ToString();
            }
            catch
            {
                return defaultValue;
            }
        }

        public static DateTime ConvertToDateTime(object s)
        {
            try
            {
                return Convert.ToDateTime(s);
            }
            catch
            {
                return Convert.ToDateTime("1900-01-01");
            }
        }

        public static bool ConvertToBool(object s)
        {
            try
            {
                return Convert.ToBoolean(s);
            }
            catch
            {
                return false;
            }
        }
        public static string MD5ToString(String argString)
        {
            MD5 md5 = new MD5CryptoServiceProvider();
            byte[] data = System.Text.Encoding.Default.GetBytes(argString);
            byte[] result = md5.ComputeHash(data);
            String strReturn = String.Empty;
            for (int i = 0; i < result.Length; i++)
                strReturn += result[i].ToString("x").PadLeft(2, '0');
            return strReturn;
        }

        public static string JiaMi(ref string key)
        {
            key = key.Replace(":", "").Replace(" ", "").Replace("_", "").Replace(".", "").Replace("-", "").Replace(",", "").ToLower();
            string key_md5_1 = Common.MD5ToString(key);
            string key_md5_2 = Common.MD5ToString(key + "genzong");
            string key_md5 = key_md5_1 + key_md5_2;
            return key_md5;
        }

        public static int ValidationKey(ref string key, string KeyEncryption, int times)
        {
            Computer c = new Computer();
            //key = c.MacAddress + c.CpuID + c.BiosSerialNumber + c.DiskID + c.ComputerName;
            key = c.CpuID + c.BiosSerialNumber;
            key = key.Replace(":", "").Replace(" ", "").Replace("_", "").Replace(".", "").Replace("-", "");

            string key_md5 = GetKeyEncryption(key);

            string vnEncryption = KeyEncryption.Substring(0, 32);

            string timesEncryption = KeyEncryption.Replace(vnEncryption, "");
            int totalTimes = Common.ConvertToInt(Common.AESDecrypt(timesEncryption));
            if (key_md5 != vnEncryption)
            {
                return 0;
            }

            if (totalTimes <= times)
            {
                return -1;
            }

            return 1;
        }

        public static string GetKeyEncryption(string key)
        {
            return MD5ToString(key + "ludan");
        }


        private static string key = "chxhzhxm";
        private static string vector = "ludan";
        public static string GetKeyEncryptionAndAes(string key, int times)
        {
            string key_md5_1 = GetKeyEncryption(key);

            string aes = AESEncrypt(times.ToString());
            //string key_md5_2 = Common.MD5ToString(times + "chxhzhxm");
            return key_md5_1 + aes;
        }

        /// <summary>
        /// AES解密，针对文本文件
        /// </summary>
        /// <param name="Data">被解密的密文</param>
        /// <param name="Key">密钥</param>
        /// <param name="Vector">密钥向量</param>
        /// <returns>明文</returns>
        public static string AESDecrypt(string Data)
        {
            try
            {
                byte[] encryptedBytes = Convert.FromBase64String(Data);
                byte[] bKey = new byte[32];
                Array.Copy(Encoding.UTF8.GetBytes(key.PadRight(bKey.Length)), bKey, bKey.Length);
                byte[] bVector = new byte[16];
                Array.Copy(Encoding.UTF8.GetBytes(vector.PadRight(bVector.Length)), bVector, bVector.Length);
                byte[] original = null;//解密后的明文
                Rijndael Aes = Rijndael.Create();
                try
                {
                    using (MemoryStream Memory = new MemoryStream(encryptedBytes))
                    {
                        //把内存流对象包装成加密对象
                        using (CryptoStream Decryptor = new CryptoStream(Memory, Aes.CreateDecryptor(bKey, bVector), CryptoStreamMode.Read))
                        {
                            //明文存储区
                            using (MemoryStream originalMemory = new MemoryStream())
                            {
                                byte[] Buffer = new byte[1024];
                                int readBytes = 0;
                                while ((readBytes = Decryptor.Read(Buffer, 0, Buffer.Length)) > 0)
                                {
                                    originalMemory.Write(Buffer, 0, readBytes);
                                }
                                original = originalMemory.ToArray();
                            }
                        }
                    }
                }
                catch
                {
                    original = null;
                }
                return Encoding.UTF8.GetString(original);
            }
            catch (Exception ex)
            {
                return "";
            }
        }

        public static string AESEncrypt(string Data)
        {
            byte[] plainBytes = Encoding.UTF8.GetBytes(Data);
            byte[] bKey = new byte[32];
            Array.Copy(Encoding.UTF8.GetBytes(key.PadRight(bKey.Length)), bKey, bKey.Length);
            byte[] bVector = new byte[16];
            Array.Copy(Encoding.UTF8.GetBytes(vector.PadRight(bVector.Length)), bVector, bVector.Length);
            byte[] Cryptograph = null;//加密后的密文
            Rijndael Aes = Rijndael.Create();
            try
            {
                using (MemoryStream Memory = new MemoryStream())
                {
                    //把内存流对象包装成加密流对象
                    using (CryptoStream Encryptor = new CryptoStream(Memory, Aes.CreateEncryptor(bKey, bVector), CryptoStreamMode.Write))
                    {
                        Encryptor.Write(plainBytes, 0, plainBytes.Length);
                        Encryptor.FlushFinalBlock();
                        Cryptograph = Memory.ToArray();
                    }
                }
            }
            catch
            {
                Cryptograph = null;
            }
            return Convert.ToBase64String(Cryptograph);
        }
    }
}
