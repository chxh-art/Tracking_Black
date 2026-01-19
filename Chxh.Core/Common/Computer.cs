using System;
using System.Collections.Generic;
using System.Management;
using System.Text;

namespace Chxh.Core
{///   <summary>   
 ///   计算机信息类 
 ///   </summary>   
    public class Computer
    {
        public string CpuID;
        public string MacAddress;
        public string DiskID;
        public string IpAddress;
        public string LoginUserName;
        public string ComputerName;
        public string SystemType;
        public string BiosSerialNumber;
        public string TotalPhysicalMemory;   //单位：M   
        private static Computer _instance;

        internal static Computer Instance()
        {
            if (_instance == null)
                _instance = new Computer();
            return _instance;
        }

        public Computer()
        {
            CpuID = GetCpuID();
            MacAddress = GetMacAddress();
            BiosSerialNumber = GetBIOSSerialNumber();
            DiskID = GetDiskID();
            IpAddress = GetIPAddress();
            LoginUserName = GetUserName();
            SystemType = GetSystemType();
            TotalPhysicalMemory = GetTotalPhysicalMemory();
            ComputerName = GetComputerName();
        }

        //获取主板序列号
        public string GetBIOSSerialNumber()
        {
            try
            {
                ManagementObjectSearcher searcher = new ManagementObjectSearcher("Select * From Win32_BIOS");
                string sBIOSSerialNumber = "";
                foreach (ManagementObject mo in searcher.Get())
                {
                    sBIOSSerialNumber = mo.GetPropertyValue("SerialNumber").ToString().Trim();
                    break;
                }
                return sBIOSSerialNumber;
            }
            catch
            {
                return "";
            }
        }

        string GetCpuID()
        {
            try
            {
                //获取CPU序列号代码   
                string cpuInfo = " ";//cpu序列号   
                using (ManagementClass cimobject1 = new ManagementClass("Win32_Processor"))
                {
                    ManagementObjectCollection moc1 = cimobject1.GetInstances();
                    foreach (ManagementObject mo in moc1)
                    {
                        cpuInfo = mo.Properties["ProcessorId"].Value.ToString();
                        mo.Dispose();
                    }
                }
                return cpuInfo;
            }
            catch
            {
                return "unknow";
            }
            finally
            {
            }

        }
        string GetMacAddress()
        {
            try
            {
                List<string> macList = new List<string>();
                // 获取网卡硬件地址   
                string mac = " ";
                using (ManagementClass cimobject1 = new ManagementClass("Win32_NetworkAdapterConfiguration"))
                {
                    ManagementObjectCollection moc1 = cimobject1.GetInstances();
                    foreach (ManagementObject mo in moc1)
                    {
                        if ((bool)mo["IPEnabled"] == true)
                        {
                            macList.Add(mo["MacAddress"].ToString());
                            //mac = mo["MacAddress"].ToString();
                            //mo.Dispose();
                            //break;
                        }
                    }
                }

                macList.Sort();

                if (macList.Count > 0)
                {
                    foreach (string item in macList)
                    {
                        mac += item;
                    }
                }
                return mac;
            }
            catch
            {
                return "unknow ";
            }
            finally
            {
            }
        }
        string GetIPAddress()
        {
            try
            {
                //获取IP地址   
                string st = " ";
                ManagementClass mc = new ManagementClass("Win32_NetworkAdapterConfiguration");
                ManagementObjectCollection moc = mc.GetInstances();
                foreach (ManagementObject mo in moc)
                {
                    if ((bool)mo["IPEnabled"] == true)
                    {
                        //st=mo[ "IpAddress "].ToString();   
                        System.Array ar;
                        ar = (System.Array)(mo.Properties["IpAddress"].Value);
                        st = ar.GetValue(0).ToString();
                        break;
                    }
                }
                moc = null;
                mc = null;
                return st;
            }
            catch
            {
                return "unknow ";
            }
            finally
            {
            }

        }

        string GetDiskID()
        {
            try
            {
                //获取硬盘ID   
                List<string> hdList = new List<string>();
                string HDid = " ";
                using (ManagementClass cimobject1 = new ManagementClass("Win32_DiskDrive"))
                {
                    ManagementObjectCollection moc1 = cimobject1.GetInstances();
                    foreach (ManagementObject mo in moc1)
                    {
                        hdList.Add(mo.Properties["Model"].Value.ToString());
                        //HDid = mo.Properties["Model"].Value.ToString(); ;
                        mo.Dispose();
                    }
                }

                hdList.Sort();

                if (hdList.Count > 0)
                {
                    foreach (string item in hdList)
                    {
                        HDid += item;
                    }
                }
                return HDid;
            }
            catch
            {
                return "unknow";
            }
            finally
            {
            }

        }

        ///   <summary>   
        ///   操作系统的登录用户名   
        ///   </summary>   
        ///   <returns> </returns>   
        string GetUserName()
        {
            try
            {
                string st = " ";
                ManagementClass mc = new ManagementClass("Win32_ComputerSystem");
                ManagementObjectCollection moc = mc.GetInstances();
                foreach (ManagementObject mo in moc)
                {

                    st = mo["UserName"].ToString();

                }
                moc = null;
                mc = null;
                return st;
            }
            catch
            {
                return "unknow";
            }
            finally
            {
            }

        }

        ///   <summary>   
        ///   PC类型   
        ///   </summary>   
        ///   <returns> </returns>   
        string GetSystemType()
        {
            try
            {
                string st = " ";
                ManagementClass mc = new ManagementClass("Win32_ComputerSystem");
                ManagementObjectCollection moc = mc.GetInstances();
                foreach (ManagementObject mo in moc)
                {

                    st = mo["SystemType"].ToString();

                }
                moc = null;
                mc = null;
                return st;
            }
            catch
            {
                return "unknow";
            }
            finally
            {
            }

        }

        ///   <summary>   
        ///   物理内存   
        ///   </summary>   
        ///   <returns> </returns>   
        string GetTotalPhysicalMemory()
        {
            try
            {

                string st = " ";
                ManagementClass mc = new ManagementClass("Win32_ComputerSystem");
                ManagementObjectCollection moc = mc.GetInstances();
                foreach (ManagementObject mo in moc)
                {

                    st = mo["TotalPhysicalMemory"].ToString();

                }
                moc = null;
                mc = null;
                return st;
            }
            catch
            {
                return "unknow";
            }
            finally
            {
            }
        }
        ///   <summary>   
        ///     获取计算机名称 
        ///   </summary>   
        ///   <returns> </returns>   
        string GetComputerName()
        {
            try
            {
                return System.Environment.GetEnvironmentVariable("ComputerName");
            }
            catch
            {
                return "unknow";
            }
            finally
            {
            }
        }
    }
}