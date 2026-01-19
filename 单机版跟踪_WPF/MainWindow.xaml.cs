using Chxh.Core;
using Microsoft.Win32;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace 单机版跟踪_WPF
{
    /// <summary>
    /// MainWindow.xaml 的交互逻辑
    /// </summary>
    public partial class MainWindow : Window
    {
        public int BgType = 1;
        Point targetPoint;
        UIElement targetElement;
        double top;
        public int bootsNumber = 0;
        int inningsNumber = 0;
        public string minMax = "";
        public string minBet = "";
        public string maxBet = "";
        public string minBet_T = "";
        public string maxBet_T = "";
        public string minBet_D = "";
        public string maxBet_D = "";
        public string minBet_L = "";
        public string maxBet_L = "";
        public string minBet_P = "";
        public string maxBet_P = "";
        public string minBet_X = "";
        public string maxBet_X = "";
        public string gongGao = "";
        public string tablet = "";
        public string logoUrl = "";

        public string backgroundColor = "";
        public int isDaLuShowLX = 0;
        public int isResultShowLX = 0;
        public int isDaLuShowLucky = 0;
        public int isResultShowLucky = 0;
        public int IsShowTime = 0;
        public int timeType = 0;
        public int language = 0;
        public int SXLOnOff = 0;
        private string WenJianJia = "";

        public string com = "";
        public int rate = 0;
        public int tanChu = 0;
        int realColumn = 0;
        int realColumn_Hidden = 0;
        int jy = 0;
        int b6 = 0;
        int l7 = 0;
        int x8 = 0;

        Dictionary<ResultEnum, int> resultCount = new Dictionary<ResultEnum, int>();
        List<ResultInfo> ResultList = new List<ResultInfo>();

        List<DaLuEntity> allList = new List<DaLuEntity>();
        DictionaryCloneable<int, LuZhiEntity> DaLuListNew = new DictionaryCloneable<int, LuZhiEntity>();
        DictionaryCloneable<int, LuZhiEntity> DaLuListNew_Hidden = new DictionaryCloneable<int, LuZhiEntity>();
        DictionaryCloneable<int, LuZhiEntity> DaYanZiList = new DictionaryCloneable<int, LuZhiEntity>();
        DictionaryCloneable<int, LuZhiEntity> XiaoLuList = new DictionaryCloneable<int, LuZhiEntity>();
        DictionaryCloneable<int, LuZhiEntity> XQLuList = new DictionaryCloneable<int, LuZhiEntity>();
        List<DaLuEntity> TaiWanList = new List<DaLuEntity>();

        static List<byte> secList = new List<byte>();
        System.Timers.Timer timer = new System.Timers.Timer();
        System.Timers.Timer timer_Result = new System.Timers.Timer();

        //List<DaLuEntity> TaiWanList = new List<DaLuEntity>();
        //DispatcherTimer timer = new DispatcherTimer();
        //DispatcherTimer shan_timer = new DispatcherTimer();
        //MediaPlayer player = new MediaPlayer();
        public bool IsValidation = true;

        string rr = "";
        string r_pair = "";

        private static SerialPort serialPort = null;

        private static Dictionary<int, PuKeEntity> PlayerDic = new Dictionary<int, PuKeEntity>();
        private static Dictionary<int, PuKeEntity> BankerDic = new Dictionary<int, PuKeEntity>();

        public MediaPlayer player = new MediaPlayer();
        Dictionary<int, PuKeEntity> t_p = new Dictionary<int, PuKeEntity>();
        Dictionary<int, PuKeEntity> t_b = new Dictionary<int, PuKeEntity>();

        int banben = 1;
        int UseTimes = 0;

        public void WindowLoad()
        {
            InitializeComponent();
            resultCount.Add(ResultEnum.Zhuang, 0);
            resultCount.Add(ResultEnum.Xian, 0);
            resultCount.Add(ResultEnum.He, 0);
            resultCount.Add(ResultEnum.ZhuangDui, 0);
            resultCount.Add(ResultEnum.XianDui, 0);
            resultCount.Add(ResultEnum.XingYun6, 0);
            resultCount.Add(ResultEnum.Dragon7, 0);
            resultCount.Add(ResultEnum.Bear8, 0);


            this.KeyDown += MainWindow_KeyDown;

            timer.Elapsed += new ElapsedEventHandler(TimerEvent);
            timer.Interval = 1000;
            timer.Start();

            timer_Result.Elapsed += new ElapsedEventHandler(TimerResultEvent);

            init();
        }

        public MainWindow()
        {
            //DataTable dt = new Bussiness().GetKeyConfigInfo();
            //string KeyEncryption = dt.Rows[0]["KeyEncryption"].ToString();
            //UseTimes = Common.ConvertToInt(dt.Rows[0]["Times"], -1);

            //if (IsValidation == true)
            //{
            //    string key = "";
            //    int valResult = ValidationKey(ref key, KeyEncryption, useTimes);
            //    if (valResult == 0)
            //    {
            //        ValidationWindow win = new ValidationWindow();
            //        win.Key = key;
            //        win.Times = UseTimes;
            //        win.init();
            //        win.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            //        win.Show();
            //        this.Close();
            //    }
            //    else if (valResult == -1)
            //    {
            //        Exit();
            //    }
            //    else
            //    {
            //        WindowLoad(useTimes);
            //    }
            //}
            //else
            //{
            WindowLoad();
            //}
        }


        public int ValidationKey(ref string key, string KeyEncryption, int times)
        {
            try
            {
                return Common.ValidationKey(ref key, KeyEncryption, times);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                return -1;
            }
        }

        public void OpenSerialPort()
        {
            if (com == "")
            {
                return;
            }
            if (list.Contains(com) == false)
            {
                if (language == 0)
                {
                    DispatcherMessageBox("COM口不存在，请先设置");
                }
                else
                {
                    DispatcherMessageBox("COM port does not exist, please set it first");
                }
                return;
            }

            if (serialPort != null && serialPort.IsOpen)
            {
                serialPort.Close();
            }

            secList.Clear();
            //new Bussiness().AddLog("开启牌靴");
            //PlayerDic.Clear();
            //BankerDic.Clear();
            serialPort = new SerialPort();
            //设置参数
            serialPort.PortName = com; //通信端口
            serialPort.BaudRate = Common.ConvertToInt(rate); //串行波特率
            serialPort.DataBits = 8; //每个字节的标准数据位长度
            serialPort.StopBits = StopBits.One; //设置每个字节的标准停止位数
            serialPort.Parity = Parity.None; //设置奇偶校验检查协议
            serialPort.ReadTimeout = 50; //单位毫秒
            serialPort.WriteTimeout = 50; //单位毫秒

            serialPort.ReceivedBytesThreshold = 1;
            serialPort.DataReceived += new SerialDataReceivedEventHandler(CommDataReceived); //设置数据接收事件（监听）

            try
            {
                serialPort.Open(); //打开串口
            }
            catch (Exception ex)
            {
                if (language == 0)
                {
                    DispatcherMessageBox("串行端口打开失败！具体原因：" + ex.Message);
                }
                else
                {
                    DispatcherMessageBox("Serial port opening failed! Specific reasons：" + ex.Message);
                }
            }
        }

        private void DispatcherMessageBox(string str)
        {
            Dispatcher.Invoke(() =>
            {
                MessageBox.Show(str);
            });
        }

        private List<string> list = new List<string>();
        private void GetComlist(bool isUseReg)
        {
            try
            {
                if (isUseReg)
                {
                    RegistryKey RootKey = Registry.LocalMachine;
                    RegistryKey Comkey = RootKey.OpenSubKey(@"HARDWARE\DEVICEMAP\SERIALCOMM");

                    String[] ComNames = Comkey.GetValueNames();

                    foreach (String ComNamekey in ComNames)
                    {
                        string TemS = Comkey.GetValue(ComNamekey).ToString();
                        list.Add(TemS);
                    }
                }
                else
                {
                    foreach (string com in SerialPort.GetPortNames())  //自动获取串行口名称  
                        list.Add(com);
                }
            }
            catch
            {
                if (language == 0)
                {
                    DispatcherMessageBox("串行端口检查异常");
                }
                else
                {
                    DispatcherMessageBox("Serial port check exception");
                }
                System.Environment.Exit(0); //彻底退出应用程序   
            }
        }

        private string ConverToString(Byte[] buffer)
        {
            string str = "";
            for (int i = 0; i < buffer.Length; i++)
            {
                str += "-" + buffer[i];
            }

            if (str == "")
            {
                return str;
            }

            return str.Remove(0, 1);
        }

        byte lastSec = 0;
        /// <summary>
        /// 串口数据处理函数
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void CommDataReceived(Object sender, SerialDataReceivedEventArgs e)
        {
            int len = serialPort.BytesToRead;
            while (true)
            {
                Thread.Sleep(50);
                if (len == serialPort.BytesToRead)
                {
                    break;
                }
                else
                {
                    len = serialPort.BytesToRead;
                }
            }

            Byte[] buffer = new byte[len];
            serialPort.Read(buffer, 0, len);

            //Bussiness b = new Bussiness();
            //b.AddLog(ConverToString(buffer));
            //b.AddLog(len.ToString());

            //Bussiness b = new Bussiness();
            ThreadStart ts = new ThreadStart(() =>
            {
                {
                    dealReceive(len, buffer);
                }
            });
            Thread t = new Thread(ts);
            t.IsBackground = true;
            t.Start();
            //b.AddLog("开始接收串口信息");
            //Comm.BytesToRead中为要读入的字节长度
            Task.Run(() => dealReceive(buffer.Length, buffer));
        }

        private object lock_object = new object();
        private void dealReceive(int len, byte[] buffer)
        {
            Bussiness b = new Bussiness();
            try
            {
                //b.AddLog("开始线程处理");
                lock (lock_object)
                {
                    if (len > 24)
                    {
                        int index = 0;
                        while (index < len)
                        {
                            //b.AddLog("循环开始");

                            Byte[] readBuffer = new Byte[3];
                            Array.Copy(buffer, index, readBuffer, 0, 3);
                            byte sec = readBuffer[1];

                            //b.AddLog(ConverToString(readBuffer));


                            string third = readBuffer[2].ToString("X2");
                            //b.AddLog("消息计数器:" + sec);
                            if (secList.Contains<byte>(sec))
                            {
                                //b.AddLog("计数器存在");
                                switch (third)
                                {
                                    case "53":
                                    case "50":
                                    case "65":
                                    case "4C":
                                    case "4D":
                                        index += 6;
                                        break;
                                    case "47":
                                    case "45":
                                        index += 7;
                                        break;
                                    default:
                                        index += 8;
                                        break;
                                }
                            }
                            else
                            {
                                //if (rd != null)
                                //{
                                //    //b.AddLog("关闭弹出框");
                                //    Application.Current.Dispatcher.BeginInvoke(
                                //        DispatcherPriority.Background,
                                //        new Action(() => Stop())
                                //    );
                                //}

                                lastSec = sec;
                                if (secList.Count >= 8)
                                {
                                    //b.AddLog("清空seclist");
                                    secList.Clear();
                                }
                                secList.Add(sec);
                                //b.AddLog("third:" + third);
                                switch (third)
                                {
                                    case "53":
                                        index += 6;
                                        break;
                                    case "45":
                                        index += 7;
                                        t_p = new Dictionary<int, PuKeEntity>();
                                        t_b = new Dictionary<int, PuKeEntity>();

                                        PlayerDic.Clear();
                                        BankerDic.Clear();
                                        LastWeiZhiString = "";
                                        break;
                                    case "50":
                                    case "65":
                                    case "4C":
                                    case "4D":
                                        index += 6;
                                        secList.Clear();
                                        break;
                                    case "47":
                                        readBuffer = new Byte[4];
                                        Array.Copy(buffer, index + 3, readBuffer, 0, 4);
                                        //b.AddLog(ConverToString(readBuffer));

                                        Application.Current.Dispatcher.BeginInvoke(
                                            DispatcherPriority.Background,
                                            new Action(() => paiXueOpen(readBuffer[0]))
                                        );

                                        secList.Clear();
                                        secList.Add(sec);

                                        index += 7;
                                        break;
                                    case "00":
                                        index += 8;
                                        break;
                                    default:
                                        readBuffer = new Byte[5];
                                        Array.Copy(buffer, index + 3, readBuffer, 0, 5);
                                        //b.AddLog(ConverToString(readBuffer));

                                        Application.Current.Dispatcher.BeginInvoke(
                                            DispatcherPriority.Background,
                                            new Action(() => SetDianShu(readBuffer[1], readBuffer[0]))
                                        );

                                        index += 8;
                                        break;
                                }

                            }
                        }
                    }
                    else
                    {
                        //b.AddLog("无需循环");
                        Byte[] readBuffer = new Byte[len > 8 ? 8 : len];

                        //serialPort.Read(readBuffer, i * 8, 8); //将数据读入缓存
                        Array.Copy(buffer, 0, readBuffer, 0, len > 8 ? 8 : len);
                        //b.AddLog(ConverToString(readBuffer));

                        byte sec = readBuffer[1];
                        string third = readBuffer[2].ToString("X2");
                        //b.AddLog("third:" + third);
                        //b.AddLog("消息计数器:" + sec);
                        if (secList.Contains<byte>(sec))
                        {
                            //b.AddLog("计数器存在");
                            return;
                        }

                        //if (rd != null)
                        //{
                        //    //b.AddLog("关闭弹出框");
                        //    Application.Current.Dispatcher.BeginInvoke(
                        //        DispatcherPriority.Background,
                        //        new Action(() => Stop())
                        //    );
                        //}

                        if (secList.Count >= 8)
                        {
                            //b.AddLog("清空seclist");
                            secList.Clear();
                        }
                        secList.Add(sec);



                        //b.AddLog("消息计数器:" + sec);

                        switch (third)
                        {
                            case "45":
                                t_p = new Dictionary<int, PuKeEntity>();
                                t_b = new Dictionary<int, PuKeEntity>();

                                PlayerDic.Clear();
                                BankerDic.Clear();
                                LastWeiZhiString = "";
                                break;
                            case "53":
                                secList.Clear();
                                break;
                            case "47":
                                Application.Current.Dispatcher.BeginInvoke(
                                    DispatcherPriority.Background,
                                    new Action(() => paiXueOpen(readBuffer[3]))
                                );
                                break;
                            case "44":
                                Application.Current.Dispatcher.BeginInvoke(
                                    DispatcherPriority.Background,
                                    new Action(() => SetDianShu(readBuffer[4], readBuffer[3]))
                                );
                                break;
                        }
                    }

                    //b.AddLog("接收消息结束");
                }
            }
            catch (Exception ex)
            {
                //b.AddLog(ex.Message);
                if (language == 0)
                {
                    MessageBox.Show("接收返回消息异常！具体原因：" + ex.ToString());
                }
                else
                {
                    MessageBox.Show("Received return message exception! Specific reasons：" + ex.ToString());
                }
            }
        }

        private string GeResultString(byte jg)
        {
            string jieGuoString = Convert.ToString(jg, 2);
            string result = "";
            switch (jieGuoString.Substring(1, 3))
            {
                case "001":
                    result = "2";
                    break;
                case "010":
                    result = "3";
                    break;
                case "100":
                    result = "1";
                    break;
            }

            switch (jieGuoString.Substring(6, 2))
            {
                case "01":
                    result += ",5";
                    break;
                case "10":
                    result += ",4";
                    break;
                case "11":
                    result += ",4,5";
                    break;
            }

            return result;
        }

        private string GeWeiZhiString(byte wz)
        {
            string weizhiString = Convert.ToString(wz, 2);
            if (weizhiString.Substring(1, 3) == "000")
            {

                return "发给闲家";
            }
            else
            {
                return "发给庄家";
            }
        }

        private static string LastWeiZhiString = "";
        public void SetDianShu(byte hs, byte wz)
        {
            string huaSeString = Convert.ToString(hs, 2);
            string huaSe = "";
            switch (huaSeString.Substring(1, 3))
            {
                case "001":
                    huaSe = "fk";
                    break;
                case "010":
                    huaSe = "mh";
                    break;
                case "011":
                    huaSe = "ht";
                    break;
                case "100":
                    huaSe = "hx";
                    break;
            }

            int dianShu = Convert.ToInt32(huaSeString.Substring(4, 4), 2);


            string weizhiString = Convert.ToString(wz, 2);

            PuKeEntity model = new PuKeEntity();
            model.DianShu = dianShu;
            model.HuaSe = huaSe;

            int index = 0;
            if (weizhiString.Substring(1, 3) == "000")
            {
                index = PlayerDic.Count;

                if (LastWeiZhiString == "000")
                {
                    //new Bussiness().AddLog("替换闲:" + dianShu);
                    if (PlayerDic.ContainsKey(index))
                    {
                        PlayerDic[index] = model;
                    }
                    else
                    {
                        PlayerDic.Add(index, model);
                    }
                }
                else
                {
                    index++;
                    PlayerDic.Add(index, model);
                    //new Bussiness().AddLog("发给闲:" + dianShu);
                }

            }
            else if (weizhiString.Substring(1, 3) == "001")
            {
                index = BankerDic.Count;
                index++;
                BankerDic.Add(index, model);
                //new Bussiness().AddLog("发给庄:" + dianShu);
            }
            else if (weizhiString.Substring(1, 3) == "100")
            {
                newBoot(1);
            }
            else
            {
                secList.Clear();
            }

            LastWeiZhiString = weizhiString.Substring(1, 3);
        }


        public void Stop()
        {
            //try
            //{
            //    if (rd == null)
            //    {
            //        return;
            //    }
            //    rd.Close();
            //    rd = null;
            //    //new Bussiness().AddLog("关闭弹出框成功");
            //}
            //catch (Exception ex)
            //{
            //    //new Bussiness().AddLog(ex.Message);
            //}
        }

        private void MainWindow_KeyDown(object sender, KeyEventArgs e)
        {
            //SetDialog();
            //MessageBox.Show(e.Key.ToString());
            switch (e.Key)
            {
                case Key.NumPad1:
                    setResult("1");
                    break;
                case Key.NumPad2:
                    setResult("3");
                    break;
                case Key.NumPad3:
                    setResult("2");
                    break;
                case Key.NumPad4:
                    setPair(",4");
                    break;
                case Key.NumPad5:
                    setPair(",4,5");
                    break;
                case Key.NumPad6:
                    setPair(",5");
                    break;
                case Key.NumPad7:
                    newBoot();
                    break;
                case Key.NumPad8:
                    keyCheXiao();
                    break;
                case Key.NumPad9:
                    l7 = 1;
                    KeySetResultBig();
                    break;
                case Key.NumPad0:
                    x8 = 1;
                    KeySetResultBig();
                    break;
                case Key.Add:
                    b6 = 1;
                    KeySetResultBig();
                    break;
                case Key.Enter:
                    keyOpen();
                    break;
                case Key.Multiply:
                    string msg = "", title = "";
                    if (language == 0)
                    {
                        msg = "是否确定退出?";
                        title = "提示";
                    }
                    else
                    {
                        msg = "Are you sure to exit?";
                        title = "warning";
                    }
                    if (MessageBoxResult.Cancel == MessageBox.Show(msg, title, MessageBoxButton.OKCancel, MessageBoxImage.Question, MessageBoxResult.Cancel))
                    {
                        //MessageBox.Show("Cancel");
                        return;
                    }
                    Exit();
                    break;
                case Key.Divide:
                    SetDialog();
                    break;
                default:
                    break;
            }
        }

        public void SetBootsNumber(int b)
        {
            bootsNumber = b;
            lblXuHao.Content = bootsNumber.ToString();
        }

        public void SetDialog()
        {
            Dialog dialog = new Dialog();
            dialog.Init(language, minBet, maxBet, minBet_T, maxBet_T, minBet_D, maxBet_D, minBet_L, maxBet_L, minBet_P, maxBet_P, minBet_X, maxBet_X, tablet, gongGao, tanChu, com, rate, backgroundColor, IsShowTime, timeType, isDaLuShowLX, isResultShowLX, isDaLuShowLucky, isResultShowLucky, SXLOnOff, list);
            dialog.Owner = this;
            dialog.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            dialog.ShowDialog();
        }

        public void Exit()
        {
            Application.Current.Shutdown();
        }

        DateTime lastOpenTime = DateTime.Now;
        public void paiXueOpen(byte jg)
        {
            if ((DateTime.Now - lastOpenTime).TotalSeconds <= 5)
            {
                return;
            }

            if (PlayerDic.Count <= 0 || BankerDic.Count <= 0)
            {
                return;
            }

            lastOpenTime = DateTime.Now;
            t_p = new Dictionary<int, PuKeEntity>(PlayerDic);
            t_b = new Dictionary<int, PuKeEntity>(BankerDic);
            PlayerDic.Clear();
            BankerDic.Clear();

            string result = GeResultString(jg);
            LastWeiZhiString = "";
            openResult(result, 1);
        }

        private int GetDianShu(Dictionary<int, PuKeEntity> tempDic)
        {
            int ds = 0;
            foreach (int key in tempDic.Keys)
            {
                ds += tempDic[key].DianShu_Calc;
            }
            return ds % 10;
        }

        public void paiXuenewBoot()
        {
            newBoot(0);
        }

        public void keyOpen()
        {
            if (rr == "")
            {
                if (language == 0)
                {
                    MessageBox.Show("请先输入结果（庄、闲、和）");
                }
                else
                {
                    MessageBox.Show("Please enter the results first (Banker, Player, Tie)");
                }
                return;
            }

            t_p = new Dictionary<int, PuKeEntity>();
            t_b = new Dictionary<int, PuKeEntity>();
            openResult(rr + r_pair);
            PlayerDic.Clear();
            BankerDic.Clear();
        }

        public void keyCheXiao()
        {
            string msg = "", title = "";
            if (language == 0)
            {
                msg = "是否确认撤销?";
                title = "提示";
            }
            else
            {
                msg = "Are you sure to cancel?";
                title = "Warning";
            }
            if (MessageBoxResult.Cancel == MessageBox.Show(msg, title, MessageBoxButton.OKCancel, MessageBoxImage.Question, MessageBoxResult.Cancel))
            {
                //MessageBox.Show("Cancel");
                return;
            }
            CheXiao();
        }

        public void newBoot(int type = 0)
        {
            if (type == 0)
            {
                string msg = "", title = "";
                if (language == 0)
                {
                    msg = "是否确认新开局?";
                    title = "提示";
                }
                else
                {
                    msg = "Are you sure to start a new game?";
                    title = "Warning";
                }
                if (MessageBoxResult.Cancel == MessageBox.Show(msg, title, MessageBoxButton.OKCancel, MessageBoxImage.Question, MessageBoxResult.Cancel))
                {
                    //MessageBox.Show("Cancel");
                    return;
                }
            }

            Bussiness b = new Bussiness();
            int result = b.NewBoots(bootsNumber + 1);
            if (result > 0)
            {
                DataTable dt = b.GetResultRecorder(bootsNumber);
                JsonHelper.ToJson(dt);

                b.DeleteResult(bootsNumber);
                bootsNumber++;
                inningsNumber = 0;

                ClearData();

                lblPuShu.Content = inningsNumber.ToString();
                lblXuHao.Content = bootsNumber.ToString();
                //MessageBox.Show("In boots success");
            }

            PlayerDic.Clear();
            BankerDic.Clear();
            LastWeiZhiString = "";
            if (language == 0)
            {
                MessageBox.Show("新开局成功");
            }
            else
            {
                MessageBox.Show("New start successful");
            }
        }

        public void setResult(string temp)
        {
            rr = temp;
            b6 = 0;
            l7 = 0;
            x8 = 0;
            r_pair = "";
            KeySetResultBig();
        }

        public void setPair(string temp)
        {
            r_pair = temp;
            KeySetResultBig();
        }

        public void KeySetResultBig()
        {
            if (banben == 0)
            {
                return;
            }
            string tempResult = rr + r_pair;
            SetResultBig(tempResult, b6, l7, x8, null, null);
        }

        public void SetResultBig(string tempResult, int temp_b6, int temp_l7, int temp_x8, Dictionary<int, PuKeEntity> bankerDIc, Dictionary<int, PuKeEntity> playerDIc)
        {
            if (tempResult == "")
            {
                return;
            }

            //string tempResult = temp_rr + temp_pair;
            string url = "";
            string bg = "";
            if (CheckResult(ResultEnum.Zhuang, tempResult) == true)
            {
                if ((isDaLuShowLucky == 1 || isResultShowLucky == 1) && temp_b6 == 1)
                {
                    if (CheckResult(ResultEnum.ZhuangDui, tempResult) && CheckResult(ResultEnum.XianDui, tempResult))
                    {
                        url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "b6_zdxd.png";
                    }
                    else if (CheckResult(ResultEnum.ZhuangDui, tempResult))
                    {
                        url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "b6_zd.png";
                    }
                    else if (CheckResult(ResultEnum.XianDui, tempResult))
                    {
                        url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "b6_xd.png";
                    }
                    else
                    {
                        url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "b6.png";
                    }

                    bg = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/b6_bg.png";
                }
                else if ((isDaLuShowLX == 1 || isResultShowLX == 1) && temp_l7 == 1)
                {
                    if (CheckResult(ResultEnum.ZhuangDui, tempResult) && CheckResult(ResultEnum.XianDui, tempResult))
                    {
                        url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "long7_zdxd.png";
                    }
                    else if (CheckResult(ResultEnum.ZhuangDui, tempResult))
                    {
                        url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "long7_zd.png";
                    }
                    else if (CheckResult(ResultEnum.XianDui, tempResult))
                    {
                        url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "long7_xd.png";
                    }
                    else
                    {
                        url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "long7.png";
                    }

                    bg = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/zhuang_bg.png";
                }
                else
                {
                    if (CheckResult(ResultEnum.ZhuangDui, tempResult) && CheckResult(ResultEnum.XianDui, tempResult))
                    {
                        url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "zhuang_zdxd.png";
                    }
                    else if (CheckResult(ResultEnum.ZhuangDui, tempResult))
                    {
                        url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "zhuang_zd.png";
                    }
                    else if (CheckResult(ResultEnum.XianDui, tempResult))
                    {
                        url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "zhuang_xd.png";
                    }
                    else
                    {
                        url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "zhuang.png";
                    }

                    bg = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/zhuang_bg.png";
                }
            }
            else if (CheckResult(ResultEnum.Xian, tempResult) == true)
            {
                if ((isDaLuShowLX == 1 || isResultShowLX == 1) && temp_x8 == 1)
                {
                    if (CheckResult(ResultEnum.ZhuangDui, tempResult) && CheckResult(ResultEnum.XianDui, tempResult))
                    {
                        url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "xiong8_zdxd.png";
                    }
                    else if (CheckResult(ResultEnum.ZhuangDui, tempResult))
                    {
                        url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "xiong8_zd.png";
                    }
                    else if (CheckResult(ResultEnum.XianDui, tempResult))
                    {
                        url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "xiong8_xd.png";
                    }
                    else
                    {
                        url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "xiong8.png";
                    }
                }
                else
                {
                    if (CheckResult(ResultEnum.ZhuangDui, tempResult) && CheckResult(ResultEnum.XianDui, tempResult))
                    {
                        url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "xian_zdxd.png";
                    }
                    else if (CheckResult(ResultEnum.ZhuangDui, tempResult))
                    {
                        url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "xian_zd.png";
                    }
                    else if (CheckResult(ResultEnum.XianDui, tempResult))
                    {
                        url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "xian_xd.png";
                    }
                    else
                    {
                        url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "xian.png";
                    }
                }

                bg = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/xian_bg.png";
            }
            else
            {
                if (CheckResult(ResultEnum.ZhuangDui, tempResult) && CheckResult(ResultEnum.XianDui, tempResult))
                {
                    url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "he_zdxd.png";
                }
                else if (CheckResult(ResultEnum.ZhuangDui, tempResult))
                {
                    url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "he_zd.png";
                }
                else if (CheckResult(ResultEnum.XianDui, tempResult))
                {
                    url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "he_xd.png";
                }
                else
                {
                    url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "he.png";
                }

                bg = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/he_bg.png";
            }


            wrapResultBig.Background = new ImageBrush
            {
                ImageSource = new BitmapImage(new Uri(bg, UriKind.Absolute)),
                Stretch = Stretch.Uniform
            };

            lblResult_Big.Background = new ImageBrush
            {
                ImageSource = new BitmapImage(new Uri(url, UriKind.Absolute)),
                Stretch = Stretch.Uniform
            };


            ClearPuKe();

            SetPuKe(bankerDIc, playerDIc);
            wrapResultBig.Visibility = Visibility.Visible;
        }

        private void ClearPuKe()
        {
            lbl_zhuang_1.Background = new ImageBrush();
            lbl_zhuang_2.Background = new ImageBrush();
            lbl_zhuang_3.Background = new ImageBrush();
            lbl_xian_1.Background = new ImageBrush();
            lbl_xian_2.Background = new ImageBrush();
            lbl_xian_3.Background = new ImageBrush();
        }

        private void SetPuKe(Dictionary<int, PuKeEntity> bankerDIc, Dictionary<int, PuKeEntity> playerDIc)
        {
            string url_z = "";
            string path = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/pk/";
            string r_z = "";
            string r_x = "";
            if (bankerDIc != null)
            {
                wp_Result_Banker.Visibility = Visibility.Visible;
                foreach (int key in bankerDIc.Keys)
                {
                    url_z = "pk_" + bankerDIc[key].HuaSe + "_" + bankerDIc[key].DianShu + ".png";
                    r_z += "," + bankerDIc[key].DianShu;
                    if (key == 1)
                    {
                        lbl_zhuang_1.Background = new ImageBrush
                        {
                            ImageSource = new BitmapImage(new Uri(path + url_z, UriKind.Absolute)),
                            Stretch = Stretch.Uniform
                        };
                    }
                    else if (key == 2)
                    {
                        lbl_zhuang_2.Background = new ImageBrush
                        {
                            ImageSource = new BitmapImage(new Uri(path + url_z, UriKind.Absolute)),
                            Stretch = Stretch.Uniform
                        };
                    }
                    else
                    {
                        url_z = "pk_h_" + bankerDIc[key].HuaSe + "_" + bankerDIc[key].DianShu + ".png";
                        lbl_zhuang_3.Background = new ImageBrush
                        {
                            ImageSource = new BitmapImage(new Uri(path + url_z, UriKind.Absolute)),
                            Stretch = Stretch.Uniform
                        };
                    }
                }
            }
            else
            {
                wp_Result_Banker.Visibility = Visibility.Hidden;
            }

            if (playerDIc != null)
            {
                wp_Result_Player.Visibility = Visibility.Visible;
                foreach (int key in playerDIc.Keys)
                {
                    url_z = "pk_" + playerDIc[key].HuaSe + "_" + playerDIc[key].DianShu + ".png";
                    r_x += "," + playerDIc[key].DianShu;
                    if (key == 1)
                    {
                        lbl_xian_1.Background = new ImageBrush
                        {
                            ImageSource = new BitmapImage(new Uri(path + url_z, UriKind.Absolute)),
                            Stretch = Stretch.Uniform
                        };
                    }
                    else if (key == 2)
                    {
                        lbl_xian_2.Background = new ImageBrush
                        {
                            ImageSource = new BitmapImage(new Uri(path + url_z, UriKind.Absolute)),
                            Stretch = Stretch.Uniform
                        };
                    }
                    else
                    {
                        url_z = "pk_h_" + playerDIc[key].HuaSe + "_" + playerDIc[key].DianShu + ".png";
                        lbl_xian_3.Background = new ImageBrush
                        {
                            ImageSource = new BitmapImage(new Uri(path + url_z, UriKind.Absolute)),
                            Stretch = Stretch.Uniform
                        };
                    }
                }
            }
            else
            {
                wp_Result_Player.Visibility = Visibility.Hidden;
            }

        }

        public void SetConfig(int type)
        {
            SetWenJianJia();
            SetGongGao(type);
            Dispatcher.Invoke(() => InitConfigUI());
        }

        private void InitConfigUI()
        {
            timer_Result.Interval = tanChu * 1000;

            InitXianHong();
            SetPairLimit();


            lblTablet.Content = tablet;
            //lblMinMax.Content = minMax;
            lblBPMinMax.Content = minBet + "/" + maxBet;
            lblTieMinMax.Content = minBet_T + "/" + maxBet_T;
            lblPairMinMax.Content = minBet_P + "/" + maxBet_P;
            lblLuckyMinMax.Content = minBet_D + "/" + maxBet_D;
            lblLongMinMax.Content = minBet_L + "/" + maxBet_L;
            lblXiongMinMax.Content = minBet_X + "/" + maxBet_X;

            if (SXLOnOff == 1)
            {
                gridHeng1.Visibility = Visibility.Visible;
                gridHeng2.Visibility = Visibility.Hidden;
            }
            else
            {
                gridHeng2.Visibility = Visibility.Visible;
                gridHeng1.Visibility = Visibility.Hidden;
            }

            SetBackground();
            SetTime();
            SetLanguage();
        }

        #region 限红
        private void InitXianHong()
        {
            InitBPLimit();
            InitPairLimit();
            InitTieLimit();
            InitLuckyLimit();
            InitLongLimit();
            InitXiongLimit();
        }

        WrapPanel wpBPLimit;
        Label lblBPContent, lblBPMMContent, lblBPMinMax;
        private void InitBPLimit()
        {
            //<WrapPanel Width="515" Name="wpBP"  Height="33" Margin="0" HorizontalAlignment="Left" VerticalAlignment="Center">
            //    <Label Content="B/P" Name="lblBPContent" Width="60" FontSize="25" FontWeight="Bold" Padding="0" Height="33" Foreground="#fff500" VerticalContentAlignment="Center" HorizontalContentAlignment="Right"></Label>
            //    <Label Content="MIN/MAX:" Name="lblBPMMContent" Width="140" FontSize="25" Margin="20 0 0 0" FontWeight="Bold" Padding="0" Height="33" Foreground="#fff500" VerticalContentAlignment="Center"></Label>
            //    <Label Name="lblBPMinMax" Content="50,0000/20,000,000" Width="295" Height="33" Margin="0 0 0 0" Padding="0" HorizontalContentAlignment="Left" VerticalContentAlignment="Center" Foreground="#FFFFFF" FontSize="25" FontWeight="Bold"></Label>
            //</WrapPanel>

            wpBPLimit = new WrapPanel()
            {
                Width = 515,
                Height = 33,
                Margin = new Thickness(0),
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Center
            };

            lblBPContent = new Label()
            {
                Content = "B/P",
                Width = 60,
                FontSize = 25,
                FontWeight = FontWeights.Bold,
                Padding = new Thickness(0),
                Height = 33,
                Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#fff500")),
                VerticalContentAlignment = VerticalAlignment.Center,
                HorizontalContentAlignment = HorizontalAlignment.Right
            };

            lblBPMMContent = new Label()
            {
                Content = "MIN/MAX:",
                Width = 140,
                FontSize = 25,
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(20, 0, 0, 0),
                Padding = new Thickness(0),
                Height = 33,
                Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#fff500")),
                VerticalContentAlignment = VerticalAlignment.Center
            };

            lblBPMinMax = new Label()
            {
                Content = "50,0000/20,000,000:",
                Width = 295,
                FontSize = 25,
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(0, 0, 0, 0),
                Padding = new Thickness(0),
                Height = 33,
                Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFFFFF")),
                VerticalContentAlignment = VerticalAlignment.Center,
                HorizontalContentAlignment = HorizontalAlignment.Left
            };

            wpBPLimit.Children.Add(lblBPContent);
            wpBPLimit.Children.Add(lblBPMMContent);
            wpBPLimit.Children.Add(lblBPMinMax);
        }


        WrapPanel wpPairLimit;
        Label lblPairContent, lblPairMMContent, lblPairMinMax;
        private void InitPairLimit()
        {
            wpPairLimit = new WrapPanel()
            {
                Width = 515,
                Height = 33,
                Margin = new Thickness(0),
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Center
            };

            lblPairContent = new Label()
            {
                Content = "B/P",
                Width = 60,
                FontSize = 25,
                FontWeight = FontWeights.Bold,
                Padding = new Thickness(0),
                Height = 33,
                Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#fff500")),
                VerticalContentAlignment = VerticalAlignment.Center,
                HorizontalContentAlignment = HorizontalAlignment.Right
            };

            lblPairMMContent = new Label()
            {
                Content = "MIN/MAX:",
                Width = 140,
                FontSize = 25,
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(20, 0, 0, 0),
                Padding = new Thickness(0),
                Height = 33,
                Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#fff500")),
                VerticalContentAlignment = VerticalAlignment.Center
            };

            lblPairMinMax = new Label()
            {
                Content = "50,0000/20,000,000:",
                Width = 295,
                FontSize = 25,
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(0, 0, 0, 0),
                Padding = new Thickness(0),
                Height = 33,
                Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFFFFF")),
                VerticalContentAlignment = VerticalAlignment.Center,
                HorizontalContentAlignment = HorizontalAlignment.Left
            };

            wpPairLimit.Children.Add(lblPairContent);
            wpPairLimit.Children.Add(lblPairMMContent);
            wpPairLimit.Children.Add(lblPairMinMax);
        }


        WrapPanel wpTieLimit;
        Label lblTieContent, lblTieMMContent, lblTieMinMax;
        private void InitTieLimit()
        {
            wpTieLimit = new WrapPanel()
            {
                Width = 555,
                Height = 33,
                Margin = new Thickness(0),
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Center
            };

            lblTieContent = new Label()
            {
                Content = "B/P",
                Width = 100,
                FontSize = 25,
                FontWeight = FontWeights.Bold,
                Padding = new Thickness(0),
                Height = 33,
                Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#fff500")),
                VerticalContentAlignment = VerticalAlignment.Center,
                HorizontalContentAlignment = HorizontalAlignment.Right
            };

            lblTieMMContent = new Label()
            {
                Content = "MIN/MAX:",
                Width = 140,
                FontSize = 25,
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(20, 0, 0, 0),
                Padding = new Thickness(0),
                Height = 33,
                Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#fff500")),
                VerticalContentAlignment = VerticalAlignment.Center
            };

            lblTieMinMax = new Label()
            {
                Content = "50,0000/20,000,000:",
                Width = 295,
                FontSize = 25,
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(0, 0, 0, 0),
                Padding = new Thickness(0),
                Height = 33,
                Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFFFFF")),
                VerticalContentAlignment = VerticalAlignment.Center,
                HorizontalContentAlignment = HorizontalAlignment.Left
            };

            wpTieLimit.Children.Add(lblTieContent);
            wpTieLimit.Children.Add(lblTieMMContent);
            wpTieLimit.Children.Add(lblTieMinMax);
        }


        WrapPanel wpLuckyLimit;
        Label lblLuckyMinMax_C, lblLuckyMMContent, lblLuckyMinMax;
        private void InitLuckyLimit()
        {
            wpLuckyLimit = new WrapPanel()
            {
                Width = 555,
                Height = 33,
                Margin = new Thickness(0),
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Center
            };

            lblLuckyMinMax_C = new Label()
            {
                Content = "B/P",
                Width = 100,
                FontSize = 25,
                FontWeight = FontWeights.Bold,
                Padding = new Thickness(0),
                Height = 33,
                Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#fff500")),
                VerticalContentAlignment = VerticalAlignment.Center,
                HorizontalContentAlignment = HorizontalAlignment.Right
            };

            lblLuckyMMContent = new Label()
            {
                Content = "MIN/MAX:",
                Width = 140,
                FontSize = 25,
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(20, 0, 0, 0),
                Padding = new Thickness(0),
                Height = 33,
                Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#fff500")),
                VerticalContentAlignment = VerticalAlignment.Center
            };

            lblLuckyMinMax = new Label()
            {
                Content = "50,0000/20,000,000:",
                Width = 295,
                FontSize = 25,
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(0, 0, 0, 0),
                Padding = new Thickness(0),
                Height = 33,
                Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFFFFF")),
                VerticalContentAlignment = VerticalAlignment.Center,
                HorizontalContentAlignment = HorizontalAlignment.Left
            };

            wpLuckyLimit.Children.Add(lblLuckyMinMax_C);
            wpLuckyLimit.Children.Add(lblLuckyMMContent);
            wpLuckyLimit.Children.Add(lblLuckyMinMax);
        }


        WrapPanel wpLongLimit;
        Label lblLongContent, lblLongMMContent, lblLongMinMax;
        private void InitLongLimit()
        {
            wpLongLimit = new WrapPanel()
            {
                Width = 595,
                Height = 33,
                Margin = new Thickness(0),
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Center
            };

            lblLongContent = new Label()
            {
                Content = "B/P",
                Width = 135,
                FontSize = 25,
                FontWeight = FontWeights.Bold,
                Padding = new Thickness(0),
                Height = 33,
                Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#fff500")),
                VerticalContentAlignment = VerticalAlignment.Center,
                HorizontalContentAlignment = HorizontalAlignment.Right
            };

            lblLongMMContent = new Label()
            {
                Content = "MIN/MAX:",
                Width = 140,
                FontSize = 25,
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(20, 0, 0, 0),
                Padding = new Thickness(0),
                Height = 33,
                Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#fff500")),
                VerticalContentAlignment = VerticalAlignment.Center
            };

            lblLongMinMax = new Label()
            {
                Content = "50,0000/20,000,000:",
                Width = 295,
                FontSize = 25,
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(0, 0, 0, 0),
                Padding = new Thickness(0),
                Height = 33,
                Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFFFFF")),
                VerticalContentAlignment = VerticalAlignment.Center,
                HorizontalContentAlignment = HorizontalAlignment.Left
            };

            wpLongLimit.Children.Add(lblLongContent);
            wpLongLimit.Children.Add(lblLongMMContent);
            wpLongLimit.Children.Add(lblLongMinMax);
        }


        WrapPanel wpXiongLimit;
        Label lblXiongContent, lblXiongMMContent, lblXiongMinMax;
        private void InitXiongLimit()
        {
            wpXiongLimit = new WrapPanel()
            {
                Width = 595,
                Height = 33,
                Margin = new Thickness(0),
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Center
            };

            lblXiongContent = new Label()
            {
                Content = "B/P",
                Width = 135,
                FontSize = 25,
                FontWeight = FontWeights.Bold,
                Padding = new Thickness(0),
                Height = 33,
                Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#fff500")),
                VerticalContentAlignment = VerticalAlignment.Center,
                HorizontalContentAlignment = HorizontalAlignment.Right
            };

            lblXiongMMContent = new Label()
            {
                Content = "MIN/MAX:",
                Width = 140,
                FontSize = 25,
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(20, 0, 0, 0),
                Padding = new Thickness(0),
                Height = 33,
                Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#fff500")),
                VerticalContentAlignment = VerticalAlignment.Center
            };

            lblXiongMinMax = new Label()
            {
                Content = "50,0000/20,000,000:",
                Width = 295,
                FontSize = 25,
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(0, 0, 0, 0),
                Padding = new Thickness(0),
                Height = 33,
                Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFFFFF")),
                VerticalContentAlignment = VerticalAlignment.Center,
                HorizontalContentAlignment = HorizontalAlignment.Left
            };

            wpXiongLimit.Children.Add(lblXiongContent);
            wpXiongLimit.Children.Add(lblXiongMMContent);
            wpXiongLimit.Children.Add(lblXiongMinMax);
        }
        #endregion

        private void SetLanguage()
        {
            if (language == 0)
            {
                lblTieContent.Content = "和";
                lblPairContent.Content = "對子";
                lblLuckyMinMax_C.Content = "幸運6";
                lblBPContent.Content = "庄/閑";
                lblLongContent.Content = "龍7";
                lblXiongContent.Content = "熊8";
                lblXuHao_C.Content = "靴次:";
                lblTablet_C.Content = "枱号:";
                lblPuShu_C.Content = "局数 GAME NUMBER";

                lblBPMMContent.Content = "最低/最高:";
                lblPairMMContent.Content = "最低/最高:";
                lblTieMMContent.Content = "最低/最高:";
                lblLuckyMMContent.Content = "最低/最高:";
                lblLongMMContent.Content = "最低/最高:";
                lblXiongMMContent.Content = "最低/最高:";
                //lblTitle.Content = "百家樂 BACCARAT";
            }
            else if (language == 1)
            {
                lblTieContent.Content = "TIE";
                lblPairContent.Content = "PAIR";
                lblLuckyMinMax_C.Content = "LUCKY6";
                lblBPContent.Content = "B/P";
                lblLongContent.Content = "DRAGON7";
                lblXiongContent.Content = "PANDA8";
                lblXuHao_C.Content = "SHOE:";
                lblTablet_C.Content = "TABLE:";
                lblPuShu_C.Content = "GAME NUMBER";

                lblBPMMContent.Content = "MIN/MAX:";
                lblPairMMContent.Content = "MIN/MAX:";
                lblTieMMContent.Content = "MIN/MAX:";
                lblLuckyMMContent.Content = "MIN/MAX:";
                lblLongMMContent.Content = "MIN/MAX:";
                lblXiongMMContent.Content = "MIN/MAX:";
                //lblTitle.Content = "BACCARAT";
            }

            gridWin.Background = new ImageBrush
            {
                ImageSource = new BitmapImage(new Uri("pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "bg.png", UriKind.RelativeOrAbsolute)),
                Stretch = Stretch.Uniform
            };


            gridHeng1.Background = new ImageBrush
            {
                ImageSource = new BitmapImage(new Uri("pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "bg_heng_cf.png", UriKind.RelativeOrAbsolute)),
                Stretch = Stretch.Uniform,
                TileMode = TileMode.Tile
            };


            gridHeng2.Background = new ImageBrush
            {
                ImageSource = new BitmapImage(new Uri("pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "bg_heng.png", UriKind.RelativeOrAbsolute)),
                Stretch = Stretch.Uniform,
                TileMode = TileMode.Tile
            };
        }

        private void SetWenJianJia()
        {
            switch (language)
            {
                case 0:
                    WenJianJia = "";
                    break;
                case 1:
                    WenJianJia = "en/";
                    break;
            }
        }

        private void TimerEvent(object sender, ElapsedEventArgs e)
        {
            Application.Current.Dispatcher.BeginInvoke(
                DispatcherPriority.Background,
                new Action(() => SetTimeContent())
            );
        }

        private void TimerResultEvent(object sender, ElapsedEventArgs e)
        {
            timer_Result.Stop();
            Application.Current.Dispatcher.BeginInvoke(
                DispatcherPriority.Background,
                new Action(() => SetResultBigHidden())
            );
        }

        private void SetResultBigHidden()
        {
            wrapResultBig.Visibility = Visibility.Hidden;
        }

        private readonly object timeObj = new object();
        private void SetTimeContent()
        {
            lock (timeObj)
            {
                if (timeType == 1)
                {
                    lblTime.Content = DateTime.Now.ToString("HH:mm:ss");
                }
                else
                {
                    lblTime.Content = DateTime.Now.ToString("hh:mm:ss tt").Replace("上午", "AM").Replace("下午", "PM");
                }
            }
        }

        private void SetTime()
        {
            if (IsShowTime == 1)
            {
                lblTime.Visibility = Visibility.Visible;
            }
            else
            {
                lblTime.Visibility = Visibility.Hidden;
            }
        }

        private void SetPairLimit()
        {
            wpLimit.Children.Clear();

            WrapPanel wp1 = new WrapPanel()
            {
                Width = 515,
                Height = 66,
                Margin = new Thickness(0),
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Center
            };

            WrapPanel wp2 = new WrapPanel()
            {
                Width = 555,
                Height = 66,
                Margin = new Thickness(0),
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Center
            };

            WrapPanel wp3 = new WrapPanel()
            {
                Width = 595,
                Height = 66,
                Margin = new Thickness(0),
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Center
            };

            if (isDaLuShowLucky == 0 && isResultShowLucky == 0 && isDaLuShowLX == 0 && isResultShowLX == 0)
            {
                wp1.Children.Add(wpBPLimit);
                wp2.Children.Add(wpTieLimit);
                wp3.Children.Add(wpPairLimit);

                wpBPLimit.Height = 66;
                lblBPContent.Height = 66;
                lblBPMMContent.Height = 66;
                lblBPMinMax.Height = 66;

                wpPairLimit.Height = 66;
                lblPairContent.Height = 66;
                lblPairMMContent.Height = 66;
                lblPairMinMax.Height = 66;

                wpTieLimit.Height = 66;
                lblTieContent.Height = 66;
                lblTieMMContent.Height = 66;
                lblTieMinMax.Height = 66;
            }
            else
            {
                if ((isDaLuShowLucky == 1 || isResultShowLucky == 1) && (isDaLuShowLX == 1 || isResultShowLX == 1))
                {
                    wp1.Children.Add(wpBPLimit);
                    wp1.Children.Add(wpPairLimit);

                    wp2.Children.Add(wpTieLimit);
                    wp2.Children.Add(wpLuckyLimit);

                    wp3.Children.Add(wpLongLimit);
                    wp3.Children.Add(wpXiongLimit);
                }
                else
                {
                    wp1.Children.Add(wpBPLimit);
                    wpBPLimit.Height = 66;
                    lblBPContent.Height = 66;
                    lblBPMMContent.Height = 66;
                    lblBPMinMax.Height = 66;

                    wp2.Children.Add(wpTieLimit);
                    wp2.Children.Add(wpPairLimit);

                    wpPairLimit.Width = 555;
                    lblPairContent.Width = 100;

                    if (isDaLuShowLucky == 1 || isResultShowLucky == 1)
                    {
                        wpLuckyLimit.Height = 66;
                        lblLuckyMinMax_C.Height = 66;
                        lblLuckyMMContent.Height = 66;
                        lblLuckyMinMax.Height = 66;
                        wp3.Children.Add(wpLuckyLimit);
                    }
                    else
                    {
                        wp3.Children.Add(wpLongLimit);
                        wp3.Children.Add(wpXiongLimit);
                    }
                }
            }

            wpLimit.Children.Add(wp1);
            wpLimit.Children.Add(wp2);
            wpLimit.Children.Add(wp3);

            //if (isDaLuShowLucky == 1 || isResultShowLucky == 1)
            //{
            //    wpLuckyLimit.Visibility = Visibility.Visible;

            //    wpTieLimit.Height = 33;
            //    lblTieContent.Height = 33;
            //    lblTieMMContent.Height = 33;
            //    lblTieMinMax.Height = 33;
            //}
            //else
            //{
            //    wpLuckyLimit.Visibility = Visibility.Hidden;

            //    wpTieLimit.Height = 66;
            //    lblTieContent.Height = 66;
            //    lblTieMMContent.Height = 66;
            //    lblTieMinMax.Height = 66;
            //}
        }

        private void SetBackground()
        {
            if (backgroundColor == "")
            {
                backgroundColor = "#6d0100";
            }

            BrushConverter brushConverter = new BrushConverter();
            this.Background = (Brush)brushConverter.ConvertFromString(backgroundColor);
        }


        public void SetGongGao(int type)
        {
            string tempGongGao = gongGao;
            if (gongGao.Length < 100)
            {
                int len = 100 - gongGao.Length;
                for (int i = 0; i < len * 2; i++)
                {
                    tempGongGao += " ";
                }
            }

            Dispatcher.Invoke(() => SetGongGaoContent(type, tempGongGao));
        }

        private void SetGongGaoContent(int type, string gg)
        {
            if (type == 0)
            {
                lblGongGao.Content = gg;
            }
            else
            {
                lblGongGao.TextSource = gg;
            }
        }

        public void SetLogo(string logo)
        {
            try
            {
                if (File.Exists(logo))
                {
                    lblLogo.Background = new ImageBrush
                    {
                        ImageSource = new BitmapImage(new Uri(logo, UriKind.RelativeOrAbsolute)),
                        Stretch = Stretch.Fill
                    };
                }
                else
                {
                    MessageBox.Show("logo文件不存在，当前logo文件：" + logo);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("logo文件不存在，当前logo文件：" + logo);
            }
        }

        public void LoadConfig()
        {
            banben = Common.ConvertToInt(System.Configuration.ConfigurationManager.AppSettings["BanBen"]);
            Bussiness b = new Bussiness();

            DataTable configDt = b.GetConfigInfo();

            bootsNumber = Common.ConvertToInt(configDt.Rows[0]["BootsNumber"]);
            inningsNumber = Common.ConvertToInt(configDt.Rows[0]["InningsNumber"]);
            //minMax = configDt.Rows[0]["MinMax"].ToString();
            minBet = configDt.Rows[0]["MinBet"].ToString();
            maxBet = configDt.Rows[0]["MaxBet"].ToString();
            minBet_T = configDt.Rows[0]["MinBet_T"].ToString();
            maxBet_T = configDt.Rows[0]["MaxBet_T"].ToString();
            minBet_D = configDt.Rows[0]["MinBet_D"].ToString();
            maxBet_D = configDt.Rows[0]["MaxBet_D"].ToString();
            minBet_L = configDt.Rows[0]["MinBet_L"].ToString();
            maxBet_L = configDt.Rows[0]["MaxBet_L"].ToString();
            minBet_P = configDt.Rows[0]["MinBet_P"].ToString();
            maxBet_P = configDt.Rows[0]["MaxBet_P"].ToString();
            minBet_X = configDt.Rows[0]["MinBet_X"].ToString();
            maxBet_X = configDt.Rows[0]["MaxBet_X"].ToString();
            gongGao = configDt.Rows[0]["GongGao"].ToString();
            tablet = configDt.Rows[0]["TabletNumber"].ToString();
            logoUrl = configDt.Rows[0]["LogoUrl"].ToString();
            com = configDt.Rows[0]["Com"].ToString();
            rate = Common.ConvertToInt(configDt.Rows[0]["Rate"]);
            tanChu = Common.ConvertToInt(configDt.Rows[0]["tanChu"]);
            language = Common.ConvertToInt(configDt.Rows[0]["Language"]);



            backgroundColor = configDt.Rows[0]["BackgroundColor"].ToString();
            isDaLuShowLX = Common.ConvertToInt(configDt.Rows[0]["IsDaLuShowLX"]);
            isResultShowLX = Common.ConvertToInt(configDt.Rows[0]["IsResultShowLX"]);
            isDaLuShowLucky = Common.ConvertToInt(configDt.Rows[0]["IsDaLuShowLucky"]);
            isResultShowLucky = Common.ConvertToInt(configDt.Rows[0]["IsResultShowLucky"]);
            IsShowTime = Common.ConvertToInt(configDt.Rows[0]["IsShowTime"]);
            timeType = Common.ConvertToInt(configDt.Rows[0]["TimeType"]);
            SXLOnOff = Common.ConvertToInt(configDt.Rows[0]["SXLOnOff"]);


            lblPuShu.Content = inningsNumber.ToString();
            lblXuHao.Content = bootsNumber;
        }

        public void init()
        {
            LoadConfig();


            Task.Run(() => SetConfig(0));
            SetLogo(logoUrl);


            InitResultList();
            InitDaLuHidden();



            Task.Run(() => InitResultCountAnDaLu());
            Task.Run(() => InitDaYanZi());
            Task.Run(() => InitXiaoLu());
            Task.Run(() => InitXiaoQiangLu());



            wenlu();

            Task.Run(() => UpdateUserTime());
            Task.Run(() => OpenSerialPort());
        }

        public void InitXiaoQiangLu()
        {
            LoadCommonDic(DaLuListNew_Hidden, XQLuList, 1, 3, 3, ref lastXQLuResult, ref lastXQLuRow, ref lastXQLuColumn, ref lianxuXQLu);

            Dispatcher.Invoke(() => LoadXQLuPic());
        }

        public void InitXiaoLu()
        {
            LoadCommonDic(DaLuListNew_Hidden, XiaoLuList, 1, 2, 2, ref lastXiaoLuResult, ref lastXiaoLuRow, ref lastXiaoLuColumn, ref lianxuXiaoLu);

            Dispatcher.Invoke(() => LoadXiaoLuPic());
            Dispatcher.Invoke(() => LoadXiaoLuPic_H());
        }

        public void InitDaYanZi()
        {
            LoadCommonDic(DaLuListNew_Hidden, DaYanZiList, 1, 1, 1, ref lastDayanziResult, ref lastDaYanZiRow, ref lastDaYanZiColumn, ref lianxuDaYanZi);

            Dispatcher.Invoke(() => LoadDaYanziLuPic());
        }

        private void InitResultCountAnDaLu()
        {
            int i = 0;
            string tempUrl = "";
            foreach (ResultInfo model in ResultList)
            {
                SetResultCount(model.Result, model.DianShu, model.JiYing);
                loadDaLuList(DaLuListNew, model.JiYing, model.DianShu, model.Result, i, ref isFirstHe, ref lastResult, ref lastcolumn, ref lastrow, ref lianxu, ref realColumn);
                Dispatcher.Invoke(() => loadResult1Single(model.Result, model.DianShu, ref tempUrl));
                loadTaiWanList(model.Result);
                i++;
            }

            Dispatcher.Invoke(() => LoadDaLuResult());
            Dispatcher.Invoke(() => InitTongJi());
            Dispatcher.Invoke(() => loadTaiWanPic());
        }

        private void InitDaLuHidden()
        {
            int i = 0;
            foreach (ResultInfo model in ResultList)
            {
                loadDaLuList_Hidden(DaLuListNew_Hidden, model.Result, i, ref isFirstHe_Hidden, ref lastResult_Hidden, ref lastcolumn_Hidden, ref lastrow_Hidden, ref lianxu_Hidden, ref realColumn_Hidden);
                i++;
            }

            if (allList.Count <= 0)
            {
                foreach (int key in DaLuListNew_Hidden.Keys)
                {
                    allList.AddRange(DaLuListNew_Hidden[key].List.Values);
                }
            }
        }

        private void InitResultList()
        {
            DataTable resultDt = new Bussiness().GetResultRecorder(bootsNumber);

            if (resultDt != null && resultDt.Rows.Count > 0)
            {
                int i = 0;
                string tempUrl = "";
                foreach (DataRow dr in resultDt.Rows)
                {
                    ResultInfo model = new ResultInfo();

                    model.Result = dr["Result"].ToString();
                    model.BootsNumber = Common.ConvertToInt(dr["BootsNumber"]);
                    model.InningsNumber = Common.ConvertToInt(dr["InningsNumber"]);
                    model.DianShu = Common.ConvertToInt(dr["DianShu"]);
                    model.JiYing = Common.ConvertToInt(dr["jiYing"]);

                    ResultList.Add(model);

                    i++;
                }
            }
        }

        private void UpdateUserTime()
        {
            UseTimes++;
            new Bussiness().UpdateKeyConfigTimes(UseTimes);
            GetComlist(false);
        }

        private void InitTongJi()
        {
            wpTJ.Children.Clear();

            Grid grid = GetTongJi();

            SetTongJiContent();

            wpTJ.Children.Add(grid);
        }

        private void SetTongJiContent()
        {
            if (lblZhuang != null)
            {
                lblZhuang.Content = resultCount[ResultEnum.Zhuang].ToString();
            }

            if (lblXian != null)
            {
                lblXian.Content = resultCount[ResultEnum.Xian].ToString();
            }

            if (lblHe != null)
            {
                lblHe.Content = resultCount[ResultEnum.He].ToString();
            }

            if (lblZD != null)
            {
                lblZD.Content = resultCount[ResultEnum.ZhuangDui].ToString();
            }

            if (lblXD != null)
            {
                lblXD.Content = resultCount[ResultEnum.XianDui].ToString();
            }

            if (lblB6 != null)
            {
                lblB6.Content = resultCount[ResultEnum.XingYun6].ToString();
            }

            if (lblL7 != null)
            {
                lblL7.Content = resultCount[ResultEnum.Dragon7].ToString();
            }

            if (lblX8 != null)
            {
                lblX8.Content = resultCount[ResultEnum.Bear8].ToString();
            }
        }

        private Grid GetTongJi()
        {
            List<int> l = new List<int>() { 1, 2, 3, 4, 5 };
            //if (isDaLuShowPair == 1 || isResultShowPair == 1)
            //{
            //    l.Add(4);
            //    l.Add(5);
            //}

            if (isDaLuShowLucky == 1 || isResultShowLucky == 1)
            {
                l.Add(6);
            }

            if (isDaLuShowLX == 1 || isResultShowLX == 1)
            {
                l.Add(7);
                l.Add(8);
            }

            double w = 278.0 / l.Count;

            Grid grid = new Grid();
            for (int i = 0; i < l.Count; i++)
            {
                grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(w, GridUnitType.Pixel) });

                WrapPanel wp = GetRowWrapPanel(l[i], w);
                grid.Children.Add(wp);

                Grid.SetRow(wp, i);
            }

            return grid;
        }

        Label lblZhuang = null;
        Label lblXian = null;
        Label lblHe = null;
        Label lblZD = null;
        Label lblXD = null;
        Label lblB6 = null;
        Label lblL7 = null;
        Label lblX8 = null;
        private WrapPanel GetRowWrapPanel(int type, double height)
        {
            if (height > 46)
            {
                height = 46;
            }

            WrapPanel wp = new WrapPanel()
            {
                Width = 365,
                Height = height,
                Margin = new Thickness(28, 0, 0, 0),
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Center,
                Background = new ImageBrush
                {
                    ImageSource = new BitmapImage(new Uri("pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/tj_item_bg.png", UriKind.RelativeOrAbsolute)),
                    Stretch = Stretch.Uniform,
                    TileMode = TileMode.Tile,
                    AlignmentY = AlignmentY.Bottom
                }
            };

            string lblBg = "";
            string name = "";
            Label label = new Label()
            {
                Content = "",
                Width = 85,
                Height = height,
                Margin = new Thickness(0, 0, 0, 0),
                Padding = new Thickness(0),
                HorizontalContentAlignment = HorizontalAlignment.Center,
                VerticalContentAlignment = VerticalAlignment.Center,
                Foreground = new SolidColorBrush(Colors.Black),
                FontSize = 30,
                FontWeight = FontWeights.Bold
            };

            int fontsize = 30;
            switch (type)
            {
                case 1:
                    lblBg = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "r_z_b.png";
                    name = "BANKER";
                    label.Name = "lblZhuang";
                    lblZhuang = label;
                    break;
                case 2:
                    lblBg = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "r_x_b.png";
                    name = "PLAYER";
                    label.Name = "lblXian";
                    lblXian = label;
                    break;
                case 3:
                    lblBg = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "r_h_b.png";
                    name = "TIE";
                    label.Name = "lblHe";
                    lblHe = label;
                    break;
                case 4:
                    lblBg = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/r_zd_b.png";
                    name = "BANKER PAIR";
                    label.Name = "lblZD";
                    lblZD = label;
                    fontsize = 30;
                    break;
                case 5:
                    lblBg = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/r_xd_b.png";
                    name = "PLAYER PAIR";
                    label.Name = "lblXD";
                    lblXD = label;
                    fontsize = 30;
                    break;
                case 6:
                    lblBg = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/r_b6_b.png";
                    name = "LUCKY6";
                    label.Name = "lblB6";
                    lblB6 = label;
                    break;
                case 7:
                    lblBg = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/r_l7_b.png";
                    name = "DRAGON7";
                    label.Name = "lblL7";
                    lblL7 = label;
                    break;
                case 8:
                    lblBg = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/r_x8_b.png";
                    name = "PANDA8";
                    label.Name = "lblX8";
                    lblX8 = label;
                    break;
            }

            Label lblImg = new Label()
            {
                Width = height,
                Height = height,
                Margin = new Thickness(5, 0, 0, 0),
                Background = new ImageBrush
                {
                    ImageSource = new BitmapImage(new Uri(lblBg, UriKind.RelativeOrAbsolute)),
                    Stretch = Stretch.Uniform,
                    TileMode = TileMode.Tile
                }
            };

            Label lblName = new Label()
            {
                Width = 208,
                Height = height,
                Content = name,
                Margin = new Thickness(15, 0, 0, 0),
                FontSize = fontsize,
                FontWeight = FontWeights.Bold,
                Padding = new Thickness(0),
                VerticalContentAlignment = VerticalAlignment.Center
            };


            wp.Children.Add(lblImg);
            wp.Children.Add(lblName);
            wp.Children.Add(label);

            return wp;
        }


        #region 大路相关
        string lastResult;
        string lastResult_Hidden;
        int lastcolumn = 0;
        int lastcolumn_Hidden = 0;
        int lastrow = 0;
        int lastrow_Hidden = 0;
        bool isFirstHe = false;
        bool isFirstHe_Hidden = false;
        int lianxu = 0;
        int lianxu_Hidden = 0;
        bool isHengyi = false;
        private void loadDaLuList(Dictionary<int, LuZhiEntity> DaLuList, int jiYing, int dianShu, string result, int index, ref bool isFirstHe1, ref string lastResult1, ref int lastcolumn1, ref int lastrow1, ref int lianxu1, ref int t_realColumn)
        {
            DaLuEntity model = new DaLuEntity();

            model.Result = result;
            model.DianShu = dianShu;
            model.JiYing = jiYing;
            model.row = 0;
            model.Times = 0;
            model.Url = "";
            model.HeList = new List<string>();


            if (index == 0)
            {
                LuZhiEntity Column = new LuZhiEntity();
                Column.Column = 0;
                Column.Count = 0;
                Column.List = new Dictionary<int, DaLuEntity>();

                if (CheckResult(ResultEnum.He, result) == true)
                {
                    isFirstHe1 = true;
                    model.Times++;
                    model.Result = "";
                    model.HeList.Add(result);


                    DaLuList.Add(Column.Column, Column);
                    DaLuList[Column.Column].List.Add(model.row, model);
                }
                else
                {
                    Column.Count++;
                    DaLuList.Add(Column.Column, Column);
                    DaLuList[0].List.Add(model.row, model);

                    lastResult1 = result;
                }

                lastcolumn1 = 0;
                lastrow1 = 0;
            }
            else
            {
                if (CheckResult(ResultEnum.Zhuang, result) == true)
                {
                    LoadDaLuResult(DaLuList, result, model, index, ResultEnum.Zhuang, ref lastcolumn1, ref lastrow1, ref lastResult1, ref lianxu1, ref t_realColumn);
                }
                else if (CheckResult(ResultEnum.Xian, result) == true)
                {
                    LoadDaLuResult(DaLuList, result, model, index, ResultEnum.Xian, ref lastcolumn1, ref lastrow1, ref lastResult1, ref lianxu1, ref t_realColumn);

                }
                else if (CheckResult(ResultEnum.He, result) == true)
                {
                    DaLuList[lastcolumn1].List[lastrow1].Times++;
                    DaLuList[lastcolumn1].List[lastrow1].HeList.Add(result);
                }
            }
        }

        private void LoadDaLuResult(Dictionary<int, LuZhiEntity> DaLuList, string result, DaLuEntity model, int index, ResultEnum r, ref int lastcolumn1, ref int lastrow1, ref string lastResult1, ref int lianxu1, ref int t_realColumn)
        {
            int column = lastcolumn1;
            int row = lastrow1;
            if (CheckResult(r, lastResult1) == true)
            {
                bool leftSame = DaLuList.ContainsKey(lastcolumn1 - 1) && DaLuList[lastcolumn1 - 1].List.ContainsKey(lastrow1) == true && CheckResult(r, DaLuList[lastcolumn1 - 1].List[lastrow1].Result) == true && DaLuList[lastcolumn1 - 1].List[lastrow1].RealColumn == DaLuList[lastcolumn1].List[lastrow1].RealColumn;
                bool bottomHas = DaLuList[lastcolumn1].List.ContainsKey(lastrow1 + 1) == true;
                //bool nextLeftSame = DaLuList.ContainsKey(lastcolumn1 - 1) && DaLuList[lastcolumn1 - 1].List.ContainsKey(lastrow1 + 1) == true && CheckResult(r, DaLuList[lastcolumn1 - 1].List[lastrow1 + 1].Result) == true;
                bool nextLeftSame = false;
                bool nextBottomSame = DaLuList[lastcolumn1].List.ContainsKey(lastrow1 + 1) == true && CheckResult(r, DaLuList[lastcolumn1].List[lastrow1 + 1].Result) == true;
                bool endRow = lastrow1 == 5;
                if (endRow || leftSame || bottomHas || nextLeftSame || nextBottomSame)
                {
                    column = lastcolumn1 + 1;
                }
                else
                {
                    row = lastrow1 + 1;
                }

                DaLuList[lianxu1].Count++;

                if (DaLuList.ContainsKey(column) == false)
                {
                    LuZhiEntity l = new LuZhiEntity();
                    l.Column = column;
                    l.Count = 0;
                    l.List = new Dictionary<int, DaLuEntity>();
                    DaLuList.Add(l.Column, l);
                }

                model.RealRow = DaLuList[lastcolumn1].List[lastrow1].RealRow + 1;
            }
            else
            {
                row = 0;

                if (string.IsNullOrEmpty(lastResult1))
                {
                    //if (r == ResultEnum.Zhuang || r == ResultEnum.Long)
                    //{
                    //    model.Url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/hongyuan_he.png";
                    //}
                    //else
                    //{
                    //    model.Url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/lanyuan_he.png";
                    //}

                    column = 0;
                    if (DaLuList.ContainsKey(0) == false)
                    {
                        LuZhiEntity temp = new LuZhiEntity();

                        temp.Column = column;
                        temp.Count = 0;
                        temp.List = new Dictionary<int, DaLuEntity>();

                        DaLuList.Add(temp.Column, temp);
                    }

                    if (DaLuList[0].List.ContainsKey(0) == false)
                    {
                        DaLuList[0].List.Add(model.row, model);
                    }
                    else
                    {
                        //for (int j = 0; j <= lastcolumn1; j++)
                        //{
                        //    for (int i = 0; i <= lastrow1; i++)
                        //    {
                        //        if (DaLuList[j].List.ContainsKey(i))
                        //        {
                        //            DaLuList[j].List[i].Result = model.Result;
                        //        }
                        //    }
                        //}

                        if (lastrow1 == 5)
                        {
                            model.row = lastrow1;
                            model.RealRow = lastrow1;
                            model.Column = lastcolumn1 + 1;
                            model.RealColumn = DaLuList[lastcolumn1].List[lastrow1].RealColumn;

                            LuZhiEntity l = new LuZhiEntity();
                            l.Column = model.Column;
                            l.List = new Dictionary<int, DaLuEntity>();
                            DaLuList.Add(l.Column, l);
                        }
                        else
                        {
                            model.row = lastrow1 + 1;
                            model.RealRow = lastrow1 + 1;
                        }

                        //model.row = lastrow1 + 1;
                        //model.RealRow = lastrow1 + 1;
                        DaLuList[model.Column].List.Add(model.row, model);
                        DaLuList[model.Column].List[model.row].Url = model.Url;
                        DaLuList[model.Column].List[model.row].Result = model.Result;
                    }

                    row = model.row;
                    column = model.Column;
                    DaLuList[column].List[model.row].Column = column;
                    DaLuList[column].List[model.row].RealColumn = column;
                    DaLuList[column].Count++;
                }
                else
                {
                    row = model.row;
                    while (true)
                    {
                        if (DaLuList.ContainsKey(lianxu1 + 1) == true)
                        {
                            bool nextSame = DaLuList[lianxu1 + 1].List.ContainsKey(model.row + 1) == true && CheckResult(r, DaLuList[lianxu1 + 1].List[model.row + 1].Result) == true;
                            bool has = DaLuList[lianxu1 + 1].List.ContainsKey(model.row) == true;

                            if (nextSame || has)
                            {
                                lianxu1 = lianxu1 + 1;
                            }
                            else
                            {
                                DaLuList[lianxu1 + 1].Count++;
                                break;
                            }
                        }
                        else
                        {
                            LuZhiEntity l = new LuZhiEntity();
                            l.Column = lianxu1 + 1;
                            l.Count = 1;
                            l.List = new Dictionary<int, DaLuEntity>();
                            DaLuList.Add(l.Column, l);
                            break;
                        }
                    }
                    column = lianxu1 + 1;

                    lianxu1 = column;

                    t_realColumn++;
                }
            }

            if (string.IsNullOrEmpty(lastResult1) == false)
            {
                model.row = row;
                model.Column = column;
                model.RealColumn = t_realColumn;
                DaLuList[column].List.Add(model.row, model);
            }

            lastcolumn1 = column;
            lastrow1 = row;

            lastrow1 = model.row;
            lastResult1 = result;
        }

        private void LoadDaLuResult()
        {
            foreach (int key in DaLuListNew.Keys)
            {
                for (int i = 0; i <= 5; i++)
                {
                    Label label = new Label();
                    label.Name = "lbl" + key.ToString() + "_" + i.ToString();
                    label.Height = 42;
                    label.Width = 42;
                    label.FontSize = 22;
                    label.FontWeight = FontWeights.Bold;
                    //label.Foreground = new SolidColorBrush(Color.FromRgb(0, 132, 38));
                    label.HorizontalContentAlignment = System.Windows.HorizontalAlignment.Center;
                    label.VerticalContentAlignment = VerticalAlignment.Center;
                    //label.Foreground = new SolidColorBrush(Color.FromRgb(8, 214, 42));
                    label.Padding = new Thickness(0, 0, 0, 0);
                    if (key == 0)
                    {
                        if (i == 0)
                        {
                            label.Margin = new Thickness(0, 0, 0, 0);
                        }
                        else
                        {
                            label.Margin = new Thickness(0, 1, 0, 0);
                        }
                    }
                    else
                    {
                        if (i == 0)
                        {
                            label.Margin = new Thickness(1, 0, 0, 0);
                        }
                        else
                        {
                            label.Margin = new Thickness(1, 1, 0, 0);
                        }
                    }

                    if (DaLuListNew[key].List.ContainsKey(i) == true)
                    {
                        GetDaLuPic(DaLuListNew[key].List[i]);

                        string imgUrl = "";

                        if (DaLuListNew[key].List[i].Times >= 1)
                        {
                            label.Content = DaLuListNew[key].List[i].Times.ToString();
                            if (DaLuListNew[key].List[i].Url != "")
                            {
                                imgUrl = DaLuListNew[key].List[i].Url;
                                foreach (string t_r in DaLuListNew[key].List[i].HeList)
                                {
                                    if (CheckResult(ResultEnum.ZhuangDui, t_r))
                                    {
                                        if (imgUrl.IndexOf("zd") < 0)
                                        {
                                            if (imgUrl.IndexOf("xd") >= 0)
                                            {
                                                imgUrl = imgUrl.Replace("_xd_", "_zdxd_");
                                            }
                                            else
                                            {
                                                imgUrl = imgUrl.Replace("_b", "_zd_b");
                                            }
                                        }
                                    }

                                    if (CheckResult(ResultEnum.XianDui, t_r))
                                    {
                                        if (imgUrl.IndexOf("xd") < 0)
                                        {
                                            if (imgUrl.IndexOf("zd") >= 0)
                                            {
                                                imgUrl = imgUrl.Replace("_zd_", "_zdxd_");
                                            }
                                            else
                                            {
                                                imgUrl = imgUrl.Replace("_b", "_xd_b");
                                            }
                                        }
                                    }

                                    DaLuListNew[key].List[i].Url = imgUrl;
                                }

                                imgUrl = imgUrl.Replace(".png", "_h.png");
                            }
                            else
                            {
                                imgUrl = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/r_h_t.png";
                            }
                        }
                        else
                        {
                            imgUrl = DaLuListNew[key].List[i].Url;
                        }

                        label.Background = new ImageBrush
                        {
                            ImageSource = new BitmapImage(new Uri(imgUrl, UriKind.RelativeOrAbsolute)),
                            Stretch = Stretch.Uniform
                        };
                    }

                    wrapDL.Children.Add(label);
                }
            }
        }

        public void GetDaLuPic(DaLuEntity model)
        {
            if (CheckResult(ResultEnum.Zhuang, model.Result) == true)
            {
                if (isDaLuShowLucky == 1 && model.DianShu == 6)
                {
                    if (CheckResult(ResultEnum.ZhuangDui, model.Result) && CheckResult(ResultEnum.XianDui, model.Result))
                    {
                        model.Url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/d_z6_zdxd_b.png";
                    }
                    else if (CheckResult(ResultEnum.ZhuangDui, model.Result))
                    {
                        model.Url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/d_z6_zd_b.png";
                    }
                    else if (CheckResult(ResultEnum.XianDui, model.Result))
                    {
                        model.Url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/d_z6_xd_b.png";
                    }
                    else
                    {
                        model.Url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/d_z6_b.png";
                    }
                }
                else if (isDaLuShowLX == 1 && model.DianShu == 7)
                {
                    if (CheckResult(ResultEnum.ZhuangDui, model.Result) && CheckResult(ResultEnum.XianDui, model.Result))
                    {
                        model.Url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/d_l7_zdxd_b.png";
                    }
                    else if (CheckResult(ResultEnum.ZhuangDui, model.Result))
                    {
                        model.Url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/d_l7_zd_b.png";
                    }
                    else if (CheckResult(ResultEnum.XianDui, model.Result))
                    {
                        model.Url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/d_l7_xd_b.png";
                    }
                    else
                    {
                        model.Url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/d_l7_b.png";
                    }
                }
                else if (model.JiYing == 1)
                {
                    if (CheckResult(ResultEnum.ZhuangDui, model.Result) && CheckResult(ResultEnum.XianDui, model.Result))
                    {
                        model.Url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/d_z_zdxd_b_jy.png";
                    }
                    else if (CheckResult(ResultEnum.ZhuangDui, model.Result))
                    {
                        model.Url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/d_z_zd_b_jy.png";
                    }
                    else if (CheckResult(ResultEnum.XianDui, model.Result))
                    {
                        model.Url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/d_z_xd_b_jy.png";
                    }
                    else
                    {
                        model.Url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/d_z_b_jy.png";
                    }
                }
                else
                {
                    if (CheckResult(ResultEnum.ZhuangDui, model.Result) == true && CheckResult(ResultEnum.XianDui, model.Result) == true)
                    {
                        model.Url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/d_z_zdxd_b.png";
                    }
                    else if (CheckResult(ResultEnum.ZhuangDui, model.Result) == true)
                    {
                        model.Url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/d_z_zd_b.png";
                    }
                    else if (CheckResult(ResultEnum.XianDui, model.Result) == true)
                    {
                        model.Url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/d_z_xd_b.png";
                    }
                    else
                    {
                        model.Url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/d_z_b.png";
                    }
                }
            }
            else if (CheckResult(ResultEnum.Xian, model.Result) == true)
            {
                if (isDaLuShowLX == 1 && model.DianShu == 8)
                {
                    if (CheckResult(ResultEnum.ZhuangDui, model.Result) && CheckResult(ResultEnum.XianDui, model.Result))
                    {
                        model.Url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/d_x8_zdxd_b.png";
                    }
                    else if (CheckResult(ResultEnum.ZhuangDui, model.Result))
                    {
                        model.Url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/d_x8_zd_b.png";
                    }
                    else if (CheckResult(ResultEnum.XianDui, model.Result))
                    {
                        model.Url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/d_x8_xd_b.png";
                    }
                    else
                    {
                        model.Url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/d_x8_b.png";
                    }
                }
                else if (model.JiYing == 1)
                {
                    if (CheckResult(ResultEnum.ZhuangDui, model.Result) == true && CheckResult(ResultEnum.XianDui, model.Result) == true)
                    {
                        model.Url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/d_x_zdxd_b_jy.png";
                    }
                    else if (CheckResult(ResultEnum.ZhuangDui, model.Result) == true)
                    {
                        model.Url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/d_x_zd_b_jy.png";
                    }
                    else if (CheckResult(ResultEnum.XianDui, model.Result) == true)
                    {
                        model.Url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/d_x_xd_b_jy.png";
                    }
                    else
                    {
                        model.Url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/d_x_b_jy.png";
                    }
                }
                else
                {
                    if (CheckResult(ResultEnum.ZhuangDui, model.Result) == true && CheckResult(ResultEnum.XianDui, model.Result) == true)
                    {
                        model.Url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/d_x_zdxd_b.png";
                    }
                    else if (CheckResult(ResultEnum.ZhuangDui, model.Result) == true)
                    {
                        model.Url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/d_x_zd_b.png";
                    }
                    else if (CheckResult(ResultEnum.XianDui, model.Result) == true)
                    {
                        model.Url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/d_x_xd_b.png";
                    }
                    else
                    {
                        model.Url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/d_x_b.png";
                    }
                }
            }
        }






        private void loadDaLuList_Hidden(Dictionary<int, LuZhiEntity> DaLuList, string result, int index, ref bool isFirstHe1, ref string lastResult1, ref int lastcolumn1, ref int lastrow1, ref int lianxu1, ref int t_realColumn)
        {
            DaLuEntity model = new DaLuEntity();

            model.Result = result;
            model.row = 0;
            model.Times = 0;
            model.Url = "";


            if (index == 0)
            {
                LuZhiEntity Column = new LuZhiEntity();
                Column.Column = 0;
                Column.Count = 0;
                Column.List = new Dictionary<int, DaLuEntity>();

                if (CheckResult(ResultEnum.He, result) == true)
                {
                    isFirstHe1 = true;
                    model.Times++;
                    model.Result = "";


                    DaLuList.Add(Column.Column, Column);
                    DaLuList[Column.Column].List.Add(model.row, model);
                }
                else
                {
                    Column.Count++;
                    DaLuList.Add(Column.Column, Column);
                    DaLuList[0].List.Add(model.row, model);

                    lastResult1 = result;
                }

                lastcolumn1 = 0;
                lastrow1 = 0;
            }
            else
            {
                if (CheckResult(ResultEnum.Zhuang, result) == true)
                {
                    LoadDaLuResult_Hidden(DaLuList, result, model, index, ResultEnum.Zhuang, ref lastcolumn1, ref lastrow1, ref lastResult1, ref lianxu1, ref t_realColumn);
                }
                else if (CheckResult(ResultEnum.Xian, result) == true)
                {
                    LoadDaLuResult_Hidden(DaLuList, result, model, index, ResultEnum.Xian, ref lastcolumn1, ref lastrow1, ref lastResult1, ref lianxu1, ref t_realColumn);

                }
                else if (CheckResult(ResultEnum.He, result) == true)
                {
                    DaLuList[lastcolumn1].List[lastrow1].Times++;
                }
            }
        }

        private void LoadDaLuResult_Hidden(Dictionary<int, LuZhiEntity> DaLuList, string result, DaLuEntity model, int index, ResultEnum r, ref int lastcolumn1, ref int lastrow1, ref string lastResult1, ref int lianxu1, ref int t_realColumn)
        {
            int column = lastcolumn1;
            int row = lastrow1;
            if (CheckResult(r, lastResult1) == true)
            {
                bool leftSame = DaLuList.ContainsKey(lastcolumn1 - 1) && DaLuList[lastcolumn1 - 1].List.ContainsKey(lastrow1) == true && CheckResult(r, DaLuList[lastcolumn1 - 1].List[lastrow1].Result) == true;
                bool bottomHas = DaLuList[lastcolumn1].List.ContainsKey(lastrow1 + 1) == true;
                bool nextLeftSame = DaLuList.ContainsKey(lastcolumn1 - 1) && DaLuList[lastcolumn1 - 1].List.ContainsKey(lastrow1 + 1) == true && CheckResult(r, DaLuList[lastcolumn1 - 1].List[lastrow1 + 1].Result) == true;
                bool nextBottomSame = DaLuList[lastcolumn1].List.ContainsKey(lastrow1 + 2) == true && CheckResult(r, DaLuList[lastcolumn1].List[lastrow1 + 2].Result) == true;
                bool endRow = lastrow1 == 5;
                if (endRow || leftSame || bottomHas || nextLeftSame || nextBottomSame)
                {
                    column = lastcolumn1 + 1;
                }
                else
                {
                    row = lastrow1 + 1;
                }

                DaLuList[lianxu1].Count++;

                if (DaLuList.ContainsKey(column) == false)
                {
                    LuZhiEntity l = new LuZhiEntity();
                    l.Column = column;
                    l.Count = 0;
                    l.List = new Dictionary<int, DaLuEntity>();
                    DaLuList.Add(l.Column, l);
                }

                model.RealRow = DaLuList[lastcolumn1].List[lastrow1].RealRow + 1;
            }
            else
            {
                row = 0;

                if (string.IsNullOrEmpty(lastResult1))
                {
                    //if (r == ResultEnum.Zhuang || r == ResultEnum.Long)
                    //{
                    //    model.Url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/hongyuan_he.png";
                    //}
                    //else
                    //{
                    //    model.Url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/lanyuan_he.png";
                    //}

                    column = 0;
                    if (DaLuList.ContainsKey(0) == false)
                    {
                        LuZhiEntity temp = new LuZhiEntity();

                        temp.Column = column;
                        temp.Count = 0;
                        temp.List = new Dictionary<int, DaLuEntity>();

                        DaLuList.Add(temp.Column, temp);
                    }

                    if (DaLuList[0].List.ContainsKey(0) == false)
                    {
                        DaLuList[0].List.Add(model.row, model);
                    }
                    else
                    {
                        DaLuList[0].List[0].Url = model.Url;
                        DaLuList[0].List[0].Result = model.Result;
                    }


                    DaLuList[0].List[0].Column = column;
                    DaLuList[0].List[0].RealColumn = column;
                    DaLuList[0].Count++;
                }
                else
                {
                    row = model.row;
                    while (true)
                    {
                        if (DaLuList.ContainsKey(lianxu1 + 1) == true)
                        {
                            bool nextSame = DaLuList[lianxu1 + 1].List.ContainsKey(model.row + 1) == true && CheckResult(r, DaLuList[lianxu1 + 1].List[model.row + 1].Result) == true;
                            bool has = DaLuList[lianxu1 + 1].List.ContainsKey(model.row) == true;

                            if (nextSame || has)
                            {
                                lianxu1 = lianxu1 + 1;
                            }
                            else
                            {
                                DaLuList[lianxu1 + 1].Count++;
                                break;
                            }
                        }
                        else
                        {
                            LuZhiEntity l = new LuZhiEntity();
                            l.Column = lianxu1 + 1;
                            l.Count = 1;
                            l.List = new Dictionary<int, DaLuEntity>();
                            DaLuList.Add(l.Column, l);
                            break;
                        }
                    }
                    column = lianxu1 + 1;

                    lianxu1 = column;

                    t_realColumn++;
                }
            }

            if (string.IsNullOrEmpty(lastResult1) == false)
            {
                model.row = row;
                model.Column = column;
                model.RealColumn = t_realColumn;
                DaLuList[column].List.Add(model.row, model);
            }

            lastcolumn1 = column;
            lastrow1 = row;

            lastrow1 = model.row;
            lastResult1 = result;
        }


        #endregion

        #region 路子相关
        //获取开奖图片
        private string GetResultUrl(string r, int dianShu)
        {
            string back = "";
            if (CheckResult(ResultEnum.Zhuang, r) == true)
            {
                if (CheckResult(ResultEnum.ZhuangDui, r) == true && CheckResult(ResultEnum.XianDui, r) == true)
                {
                    if (isResultShowLucky == 1 && dianShu == 6)
                    {
                        back = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "r_b6_zdxd_b.png";
                    }
                    else if (isResultShowLX == 1 && dianShu == 7)
                    {
                        back = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "r_l7_zdxd_b.png";
                    }
                    else
                    {
                        back = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "r_z_zdxd_b.png";
                    }
                }
                else if (CheckResult(ResultEnum.ZhuangDui, r) == true)
                {
                    if (isResultShowLucky == 1 && dianShu == 6)
                    {
                        back = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "r_b6_zd_b.png";
                    }
                    else if (isResultShowLX == 1 && dianShu == 7)
                    {
                        back = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "r_l7_zd_b.png";
                    }
                    else
                    {
                        back = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "r_z_zd_b.png";
                    }
                }
                else if (CheckResult(ResultEnum.XianDui, r) == true)
                {
                    if (isResultShowLucky == 1 && dianShu == 6)
                    {
                        back = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "r_b6_xd_b.png";
                    }
                    else if (isResultShowLX == 1 && dianShu == 7)
                    {
                        back = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "r_l7_xd_b.png";
                    }
                    else
                    {
                        back = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "r_z_xd_b.png";
                    }
                }
                else
                {
                    if (isResultShowLucky == 1 && dianShu == 6)
                    {
                        back = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "r_b6_b.png";
                    }
                    else if (isResultShowLX == 1 && dianShu == 7)
                    {
                        back = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "r_l7_b.png";
                    }
                    else
                    {
                        back = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "r_z_b.png";
                    }
                }
            }
            else if (CheckResult(ResultEnum.Xian, r) == true)
            {
                if (CheckResult(ResultEnum.ZhuangDui, r) == true && CheckResult(ResultEnum.XianDui, r) == true)
                {
                    if (isResultShowLX == 1 && dianShu == 8)
                    {
                        back = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "r_x8_zdxd_b.png";
                    }
                    else
                    {
                        back = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "r_x_zdxd_b.png";
                    }
                }
                else if (CheckResult(ResultEnum.ZhuangDui, r) == true)
                {
                    if (isResultShowLX == 1 && dianShu == 8)
                    {
                        back = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "r_x8_zd_b.png";
                    }
                    else
                    {
                        back = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "r_x_zd_b.png";
                    }
                }
                else if (CheckResult(ResultEnum.XianDui, r) == true)
                {
                    if (isResultShowLX == 1 && dianShu == 8)
                    {
                        back = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "r_x8_xd_b.png";
                    }
                    else
                    {
                        back = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "r_x_xd_b.png";
                    }
                }
                else
                {
                    if (isResultShowLX == 1 && dianShu == 8)
                    {
                        back = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "r_x8_b.png";
                    }
                    else
                    {
                        back = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "r_x_b.png";
                    }
                }
            }
            else if (CheckResult(ResultEnum.He, r) == true)
            {
                if (CheckResult(ResultEnum.ZhuangDui, r) == true && CheckResult(ResultEnum.XianDui, r) == true)
                {
                    back = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "r_h_zdxd_b.png";
                }
                else if (CheckResult(ResultEnum.ZhuangDui, r) == true)
                {
                    back = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "r_h_zd_b.png";
                }
                else if (CheckResult(ResultEnum.XianDui, r) == true)
                {
                    back = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "r_h_xd_b.png";
                }
                else
                {
                    back = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "r_h_b.png";
                }
            }

            return back;
        }


        private void loadResult1Single(string str, int dianShu, ref string url)
        {
            url = GetResultUrl(str, dianShu);

            if (url != "")
            {
                Label lable = new Label();
                lable.Width = 54;
                lable.Height = 54;
                lable.Margin = new Thickness(1, 1, 0, 0);
                lable.Padding = new Thickness(0);

                lable.Background = new ImageBrush
                {
                    ImageSource = new BitmapImage(new Uri(url, UriKind.Absolute)),
                    Stretch = Stretch.Uniform
                };

                wrapResult.Children.Add(lable);
            }
        }

        private bool CheckResult(ResultEnum res, string r)
        {
            return ("," + r + ",").IndexOf("," + ((int)res).ToString() + ",") >= 0;
        }

        private void SetResultCount(string r, int dianShu, int jiYing)
        {
            if (CheckResult(ResultEnum.Zhuang, r) == true)
            {
                resultCount[ResultEnum.Zhuang]++;
                if (dianShu == 6)
                {
                    resultCount[ResultEnum.XingYun6]++;
                }
                else if (dianShu == 7)
                {
                    resultCount[ResultEnum.Dragon7]++;
                }
            }
            else if (CheckResult(ResultEnum.Xian, r) == true)
            {
                resultCount[ResultEnum.Xian]++;
                if (dianShu == 8)
                {
                    resultCount[ResultEnum.Bear8]++;
                }
            }
            else if (CheckResult(ResultEnum.He, r) == true)
            {
                resultCount[ResultEnum.He]++;
            }

            if (CheckResult(ResultEnum.ZhuangDui, r) == true)
            {
                resultCount[ResultEnum.ZhuangDui]++;
            }

            if (CheckResult(ResultEnum.XianDui, r) == true)
            {
                resultCount[ResultEnum.XianDui]++;
            }
        }
        #endregion




        #region 台湾路相关
        private void loadTaiWanList(string result)
        {
            if (CheckResult(ResultEnum.He, result) == true)
            {
                DaLuEntity item = new DaLuEntity();
                if (TaiWanList.Count > 0)
                {
                    item = TaiWanList[TaiWanList.Count - 1];
                    TaiWanList[TaiWanList.Count - 1].Times++;
                }
                else
                {
                    item = new DaLuEntity();
                    item.Result = result;
                    item.Url = "";
                    item.Times = 0;

                    TaiWanList.Add(item);
                    TaiWanList[TaiWanList.Count - 1].Times++;
                }
                return;
            }

            DaLuEntity model;
            if (TaiWanList.Count <= 0)
            {
                model = new DaLuEntity();
                TaiWanList.Add(model);
            }
            else
            {
                model = TaiWanList[TaiWanList.Count - 1];

                if (model.Url != "")
                {
                    model = new DaLuEntity();
                    TaiWanList.Add(model);
                }
            }

            model.Result = result;

            if (CheckResult(ResultEnum.Zhuang, result) == true)
            {
                model.Url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/d_z_b.png";
            }
            else
            {
                model.Url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/d_x_b.png";
            }
        }

        private void loadTaiWanPic()
        {
            int index = 0;
            foreach (DaLuEntity model in TaiWanList)
            {
                Label label = GetSXLLabel(index, model);
                if (label == null)
                {
                    return;
                }

                wrapSXL.Children.Add(label);

                index++;
            }
        }

        private static Label GetSXLLabel(int index, DaLuEntity dalu)
        {
            try
            {
                if (dalu.Url == "")
                {
                    return null;
                }

                Label label = new Label();
                label.Height = 41;
                label.Width = 41;
                label.FontSize = 16;
                label.Name = "lblsxl_" + index;
                label.HorizontalContentAlignment = System.Windows.HorizontalAlignment.Center;
                label.VerticalContentAlignment = System.Windows.VerticalAlignment.Center;
                label.FontWeight = FontWeights.Bold;
                label.Margin = new Thickness(0, 0, 2, 2);

                label.Background = new ImageBrush
                {
                    ImageSource = new BitmapImage(new Uri(dalu.Url, UriKind.Absolute)),
                    Stretch = Stretch.Uniform
                };

                if (dalu.Times >= 1)
                {
                    label.Content = dalu.Times.ToString();
                }

                return label;
            }
            catch (Exception ex)
            {
                string fileName = "log/" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".txt";
                JsonHelper.Write(dalu.Url + "/r/n" + ex.ToString(), fileName);
                return null;
            }
        }
        #endregion


        #region 大眼仔路相关
        int lastDaYanZiRow = 0;
        int lastDaYanZiColumn = 0;
        int lianxuDaYanZi = 0;
        string lastDayanziResult = "";
        private void LoadDaYanziLuPic()
        {
            foreach (int key in DaYanZiList.Keys)
            {
                for (int i = 0; i <= 5; i++)
                {
                    Label label = new Label();
                    label.Name = "lbl_dyz_" + key.ToString() + "_" + i.ToString();
                    label.Height = 21;
                    label.Width = 21;

                    if (key == 0 || key % 2 == 1)
                    {
                        if (i == 0 || i % 2 == 1)
                        {
                            label.Margin = new Thickness(0, 0, 0, 0);
                        }
                        else
                        {
                            label.Margin = new Thickness(0, 1, 0, 0);
                        }
                    }
                    else
                    {
                        if (i == 0 || i % 2 == 1)
                        {
                            label.Margin = new Thickness(1, 0, 0, 0);
                        }
                        else
                        {
                            label.Margin = new Thickness(1, 1, 0, 0);
                        }
                    }


                    if (DaYanZiList[key].List.ContainsKey(i) == true)
                    {
                        label.Background = new ImageBrush
                        {
                            ImageSource = new BitmapImage(new Uri(DaYanZiList[key].List[i].Url, UriKind.RelativeOrAbsolute)),
                            Stretch = Stretch.UniformToFill
                        };

                        if (DaYanZiList[key].List[i].Times > 1)
                        {
                            label.Content = DaYanZiList[key].List[i].Times.ToString();
                        }
                    }

                    wrapDYZ.Children.Add(label);
                }
            }
        }

        #endregion


        #region 小路相关
        int lastXiaoLuRow = 0;
        int lastXiaoLuColumn = 0;
        int lianxuXiaoLu = 0;
        string lastXiaoLuResult = "";
        private void LoadXiaoLuPic()
        {
            foreach (int key in XiaoLuList.Keys)
            {
                for (int i = 0; i <= 5; i++)
                {
                    Label label = new Label();
                    label.Name = "lbl_xl_" + key.ToString() + "_" + i.ToString();
                    label.Height = 21;
                    label.Width = 21;

                    if (key == 0 || key % 2 == 1)
                    {
                        if (i == 0 || i % 2 == 1)
                        {
                            label.Margin = new Thickness(0, 0, 0, 0);
                        }
                        else
                        {
                            label.Margin = new Thickness(0, 1, 0, 0);
                        }
                    }
                    else
                    {
                        if (i == 0 || i % 2 == 1)
                        {
                            label.Margin = new Thickness(1, 0, 0, 0);
                        }
                        else
                        {
                            label.Margin = new Thickness(1, 1, 0, 0);
                        }
                    }

                    if (XiaoLuList[key].List.ContainsKey(i) == true)
                    {
                        label.Background = new ImageBrush
                        {
                            ImageSource = new BitmapImage(new Uri(XiaoLuList[key].List[i].Url, UriKind.RelativeOrAbsolute)),
                            Stretch = Stretch.UniformToFill
                        };
                    }

                    wrapXL.Children.Add(label);
                }
            }
        }

        private void LoadXiaoLuPic_H()
        {
            foreach (int key in XiaoLuList.Keys)
            {
                for (int i = 0; i <= 5; i++)
                {
                    Label label = new Label();
                    label.Name = "lbl_xl_H_" + key.ToString() + "_" + i.ToString();
                    label.Height = 21;
                    label.Width = 21;

                    if (key == 0 || key % 2 == 1)
                    {
                        if (i == 0 || i % 2 == 1)
                        {
                            label.Margin = new Thickness(0, 0, 0, 0);
                        }
                        else
                        {
                            label.Margin = new Thickness(0, 1, 0, 0);
                        }
                    }
                    else
                    {
                        if (i == 0 || i % 2 == 1)
                        {
                            label.Margin = new Thickness(1, 0, 0, 0);
                        }
                        else
                        {
                            label.Margin = new Thickness(1, 1, 0, 0);
                        }
                    }

                    if (XiaoLuList[key].List.ContainsKey(i) == true)
                    {
                        label.Background = new ImageBrush
                        {
                            ImageSource = new BitmapImage(new Uri(XiaoLuList[key].List[i].Url, UriKind.RelativeOrAbsolute)),
                            Stretch = Stretch.UniformToFill
                        };
                    }

                    wrapXL_1.Children.Add(label);
                }
            }
        }

        #endregion

        #region 小强路相关
        int lastXQLuRow = 0;
        int lastXQLuColumn = 0;
        int lianxuXQLu = 0;
        string lastXQLuResult = "";
        private void LoadXQLuPic()
        {
            foreach (int key in XQLuList.Keys)
            {
                for (int i = 0; i <= 5; i++)
                {
                    Label label = new Label();
                    label.Name = "lbl_xq_" + key.ToString() + "_" + i.ToString();
                    label.Height = 21;
                    label.Width = 21;


                    if (key == 0 || key % 2 == 1)
                    {
                        if (i == 0 || i % 2 == 1)
                        {
                            label.Margin = new Thickness(0, 0, 0, 0);
                        }
                        else
                        {
                            label.Margin = new Thickness(0, 1, 0, 0);
                        }
                    }
                    else
                    {
                        if (i == 0 || i % 2 == 1)
                        {
                            label.Margin = new Thickness(1, 0, 0, 0);
                        }
                        else
                        {
                            label.Margin = new Thickness(1, 1, 0, 0);
                        }
                    }

                    if (XQLuList[key].List.ContainsKey(i) == true)
                    {
                        label.Background = new ImageBrush
                        {
                            ImageSource = new BitmapImage(new Uri(XQLuList[key].List[i].Url, UriKind.RelativeOrAbsolute)),
                            Stretch = Stretch.UniformToFill
                        };
                    }

                    wrapXQL.Children.Add(label);
                }
            }
        }

        #endregion

        #region 露纸通用
        private void LoadCommonDic(Dictionary<int, LuZhiEntity> DaLuList, Dictionary<int, LuZhiEntity> dic, int startRow, int startColumn, int type, ref string commonLastResult, ref int commonLastRow, ref int commonLastColumn, ref int commonLianXu)
        {
            int row = 0;
            int column = 0;



            for (int i = startColumn; i < DaLuList.Count; i++)
            {
                List<DaLuEntity> list = allList.FindAll(item => item.RealColumn == i).OrderBy(o => o.RealRow).ToList();

                if (list != null && list.Count > 0)
                {
                    for (int j = 0; j < list.Count; j++)
                    {
                        loadCommonDicSingle(DaLuList, list[j].RealColumn, startColumn, startRow, list[j].RealRow, type, dic, ref commonLastResult, ref commonLastRow, ref commonLastColumn, ref commonLianXu, ref row, ref column, allList);

                        //if (i == startColumn && list[j].RealRow < startRow)
                        //{
                        //    continue;
                        //}

                        //DaLuEntity model = new DaLuEntity();
                        //if (list[j].RealRow == 0)
                        //{
                        //    CheckSameCount(model, i, type);
                        //}
                        //else
                        //{
                        //    CheckHasToNone(model, i, list[j].RealRow, type);
                        //}

                        //AddToDaYanZiList(dic, model, ref commonLastResult, ref row, ref column, ref commonLastRow, ref commonLastColumn, ref commonLianXu);
                    }
                }
            }
        }


        private void loadCommonDicSingle(Dictionary<int, LuZhiEntity> DaLuList, int i, int startColumn, int startRow, int RealRow, int type, Dictionary<int, LuZhiEntity> dic, ref string commonLastResult, ref int commonLastRow, ref int commonLastColumn, ref int commonLianXu, ref int row, ref int column, List<DaLuEntity> t_all_list)
        {
            if (i <= startColumn && RealRow < startRow)
            {
                return;
            }

            DaLuEntity model = new DaLuEntity();
            if (RealRow == 0)
            {
                CheckSameCount(DaLuList, model, i, type, t_all_list);
            }
            else
            {
                CheckHasToNone(model, i, RealRow, type, t_all_list);
            }

            AddToDaYanZiList(dic, model, ref commonLastResult, ref row, ref column, ref commonLastRow, ref commonLastColumn, ref commonLianXu);
        }


        private void CheckSameCount(Dictionary<int, LuZhiEntity> DaLuList, DaLuEntity model, int column, int type, List<DaLuEntity> t_allList)
        {
            string lanPath = "";
            string hongPath = "";

            int baseNum = 2;

            switch (type)
            {
                case 1:
                    lanPath = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/lanxianquan_b.png";
                    hongPath = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/hongxianquan_b.png";
                    baseNum = 2;
                    break;
                case 2:
                    lanPath = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/lanshiyuan_b.png";
                    hongPath = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/hongshiyuan_b.png";
                    baseNum = 3;
                    break;
                case 3:
                    lanPath = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/lanxian_b.png";
                    hongPath = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/hongxian_b.png";
                    baseNum = 4;
                    break;
                default:
                    lanPath = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/lanxianquan_b.png";
                    hongPath = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/hongxianquan_b.png";
                    baseNum = 1;
                    break;
            }

            List<DaLuEntity> l1 = t_allList.FindAll(item => item.RealColumn == column - 1);
            List<DaLuEntity> l2 = t_allList.FindAll(item => item.RealColumn == column - baseNum);

            if (l1.Count == l2.Count)
            {
                model.Result = "1";
                model.Url = hongPath;
            }
            else
            {
                model.Result = "2";
                model.Url = lanPath;
            }
        }

        private void CheckHasToNone(DaLuEntity model, int column, int row, int type, List<DaLuEntity> t_all_list)
        {
            string lanPath = "";
            string hongPath = "";
            int baseNum = 1;

            switch (type)
            {
                case 1:
                    lanPath = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/lanxianquan_b.png";
                    hongPath = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/hongxianquan_b.png";
                    baseNum = 1;
                    break;
                case 2:
                    lanPath = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/lanshiyuan_b.png";
                    hongPath = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/hongshiyuan_b.png";
                    baseNum = 2;
                    break;
                case 3:
                    lanPath = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/lanxian_b.png";
                    hongPath = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/hongxian_b.png";
                    baseNum = 3;
                    break;
                default:
                    break;
            }

            List<DaLuEntity> list1 = t_all_list.FindAll(item => item.RealRow == row - 1 && item.RealColumn == column - baseNum);
            List<DaLuEntity> list2 = t_all_list.FindAll(item => item.RealRow == row && item.RealColumn == column - baseNum);

            bool b1 = list1 != null && list1.Count > 0;
            bool b2 = list2 == null || list2.Count <= 0;

            if (b1 && b2)
            {
                model.Result = "2";
                model.Url = lanPath;
            }
            else
            {
                model.Result = "1";
                model.Url = hongPath;
            }
        }

        private void AddToDaYanZiList(Dictionary<int, LuZhiEntity> dic, DaLuEntity model, ref string commonLastResult, ref int commonRow, ref int commonColumn, ref int commonLastRow, ref int commonLastColumn, ref int commonLianXu)
        {
            if (commonLastResult == "")
            {
                LuZhiEntity l = new LuZhiEntity();
                l.Column = 0;
                l.Count = 0;
                l.List = new Dictionary<int, DaLuEntity>();

                model.Column = 0;
                model.RealColumn = commonLianXu;
                model.RealRow = 0;
                dic.Add(l.Column, l);
                model.row = 0;
                dic[0].List.Add(model.row, model);
                commonLastResult = model.Result;

                return;
            }



            int column = commonLastColumn;
            int row = commonLastRow;
            if (model.Result == commonLastResult)
            {
                bool leftSame = dic.ContainsKey(commonLastColumn - 1) && dic[commonLastColumn - 1].List.ContainsKey(commonLastRow) == true && dic[commonLastColumn - 1].List[commonLastRow].Result == commonLastResult;
                bool bottomHas = dic[commonLastColumn].List.ContainsKey(commonLastRow + 1) == true;
                //bool nextLeftSame = dic.ContainsKey(commonLastColumn - 1) && dic[commonLastColumn - 1].List.ContainsKey(commonLastRow + 1) == true && dic[commonLastColumn - 1].List[commonLastRow + 1].Result == commonLastResult;
                bool nextLeftSame = false;
                bool nextBottomSame = dic[commonLastColumn].List.ContainsKey(commonLastRow + 1) == true && dic[commonLastColumn].List[commonLastRow + 1].Result == commonLastResult;
                bool endRow = commonLastRow == 5;
                if (endRow || leftSame || bottomHas || nextLeftSame || nextBottomSame)
                {
                    column = commonLastColumn + 1;
                }
                else
                {
                    row = commonLastRow + 1;
                }

                dic[commonLianXu].Count++;

                if (dic.ContainsKey(column) == false)
                {
                    LuZhiEntity l = new LuZhiEntity();
                    l.Column = column;
                    l.Count = 0;
                    l.List = new Dictionary<int, DaLuEntity>();
                    dic.Add(l.Column, l);
                }

                model.RealRow = dic[commonLastColumn].List[commonLastRow].RealRow + 1;
            }
            else
            {
                row = 0;

                row = model.row;
                while (true)
                {
                    if (dic.ContainsKey(commonLianXu + 1) == true)
                    {
                        bool nextSame = dic[commonLianXu + 1].List.ContainsKey(model.row + 1) == true && dic[commonLianXu + 1].List[model.row + 1].Result == model.Result;
                        bool has = dic[commonLianXu + 1].List.ContainsKey(model.row) == true;

                        if (nextSame || has)
                        {
                            commonLianXu = commonLianXu + 1;
                        }
                        else
                        {
                            dic[commonLianXu + 1].Count++;
                            break;
                        }
                    }
                    else
                    {
                        LuZhiEntity l = new LuZhiEntity();
                        l.Column = commonLianXu + 1;
                        l.Count = 1;
                        l.List = new Dictionary<int, DaLuEntity>();
                        dic.Add(l.Column, l);
                        break;
                    }
                }
                column = commonLianXu + 1;

                commonLianXu = column;

                model.RealRow = model.row;
            }


            model.row = row;
            model.Column = column;
            model.RealColumn = commonLianXu;
            dic[column].List.Add(model.row, model);


            commonLastColumn = column;
            commonLastRow = row;

            commonRow = row;
            commonColumn = column;

            commonLastRow = model.row;
            commonLastResult = model.Result;
        }
        #endregion

        #region 拖动
        private WrapPanel move_Wrap;
        private void canvas_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            targetElement = Mouse.DirectlyOver as UIElement;
            if (targetElement != null)
            {
                move_Wrap = wrapResult;
                targetPoint = e.GetPosition(wrapResult);
            }
        }

        private void canvas_PreviewMouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed && targetElement != null)
            {
                if (move_Wrap != wrapResult)
                {
                    return;
                }
                var pCanvas = e.GetPosition(canvas);

                double gridleft = Common.ConvertToDouble(wrapResult.GetValue(Canvas.LeftProperty));

                if (gridleft == 0 && pCanvas.X - targetPoint.X > 0)
                {
                    return;
                }

                wrapResult.SetValue(Canvas.LeftProperty, pCanvas.X - targetPoint.X > 0 ? 0 : pCanvas.X - targetPoint.X);
            }
        }

        private void canvas_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            double gridleft = Convert.ToDouble(wrapResult.GetValue(Canvas.LeftProperty));
            double gridw = wrapResult.ActualWidth;
            double vieww = canvas.ActualWidth;
            if (gridleft > 0)
            {
                wrapResult.SetValue(Canvas.LeftProperty, 0d);
            }
            if (vieww + (Math.Abs(gridleft)) > gridw)
            {
                wrapResult.SetValue(Canvas.LeftProperty, vieww - gridw);
            }
        }






        private void canvas1_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            targetElement = Mouse.DirectlyOver as UIElement;
            if (targetElement != null)
            {
                move_Wrap = wrapDL;
                targetPoint = e.GetPosition(wrapDL);
            }
        }

        private void canvas1_PreviewMouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed && targetElement != null)
            {
                if (move_Wrap != wrapDL)
                {
                    return;
                }

                var pCanvas = e.GetPosition(canvas1);

                double gridleft = Common.ConvertToDouble(wrapDL.GetValue(Canvas.LeftProperty));

                if (gridleft == 0 && pCanvas.X - targetPoint.X > 0)
                {
                    return;
                }

                wrapDL.SetValue(Canvas.LeftProperty, pCanvas.X - targetPoint.X > 0 ? 0 : pCanvas.X - targetPoint.X);
            }
        }

        private void canvas1_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            double gridleft = Convert.ToDouble(wrapDL.GetValue(Canvas.LeftProperty));
            double gridw = wrapDL.ActualWidth;
            double vieww = canvas1.ActualWidth;
            if (gridleft > 0)
            {
                wrapDL.SetValue(Canvas.LeftProperty, 0d);
            }
            if (vieww + (Math.Abs(gridleft)) > gridw)
            {
                wrapDL.SetValue(Canvas.LeftProperty, vieww - gridw);
            }
        }






        private void canvas2_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            targetElement = Mouse.DirectlyOver as UIElement;
            if (targetElement != null)
            {
                move_Wrap = wrapXQL;
                targetPoint = e.GetPosition(wrapXQL);
            }
        }

        private void canvas2_PreviewMouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed && targetElement != null)
            {
                if (move_Wrap != wrapXQL)
                {
                    return;
                }
                var pCanvas = e.GetPosition(canvas2);

                double gridleft = Common.ConvertToDouble(wrapXQL.GetValue(Canvas.LeftProperty));

                if (gridleft == 0 && pCanvas.X - targetPoint.X > 0)
                {
                    return;
                }

                wrapXQL.SetValue(Canvas.LeftProperty, pCanvas.X - targetPoint.X > 0 ? 0 : pCanvas.X - targetPoint.X);
            }
        }

        private void canvas2_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            double gridleft = Convert.ToDouble(wrapXQL.GetValue(Canvas.LeftProperty));
            double gridw = wrapXQL.ActualWidth;
            double vieww = canvas2.ActualWidth;
            if (gridleft > 0)
            {
                wrapXQL.SetValue(Canvas.LeftProperty, 0d);
            }
            if (vieww + (Math.Abs(gridleft)) > gridw)
            {
                wrapXQL.SetValue(Canvas.LeftProperty, vieww - gridw);
            }
        }






        private void canvas4_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            targetElement = Mouse.DirectlyOver as UIElement;
            if (targetElement != null)
            {
                move_Wrap = wrapSXL;
                targetPoint = e.GetPosition(wrapSXL);
            }
        }

        private void canvas4_PreviewMouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed && targetElement != null)
            {
                if (move_Wrap != wrapSXL)
                {
                    return;
                }
                var pCanvas = e.GetPosition(canvas4);

                double gridleft = Common.ConvertToDouble(wrapSXL.GetValue(Canvas.LeftProperty));

                if (gridleft == 0 && pCanvas.X - targetPoint.X > 0)
                {
                    return;
                }

                wrapSXL.SetValue(Canvas.LeftProperty, pCanvas.X - targetPoint.X > 0 ? 0 : pCanvas.X - targetPoint.X);
            }
        }

        private void canvas4_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            double gridleft = Convert.ToDouble(wrapSXL.GetValue(Canvas.LeftProperty));
            double gridw = wrapSXL.ActualWidth;
            double vieww = canvas4.ActualWidth;
            if (gridleft > 0)
            {
                wrapSXL.SetValue(Canvas.LeftProperty, 0d);
            }
            if (vieww + (Math.Abs(gridleft)) > gridw)
            {
                wrapSXL.SetValue(Canvas.LeftProperty, vieww - gridw);
            }
        }






        private void canvas3_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            targetElement = Mouse.DirectlyOver as UIElement;
            if (targetElement != null)
            {
                move_Wrap = wrapXL;
                targetPoint = e.GetPosition(wrapXL);
            }
        }

        private void canvas3_PreviewMouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed && targetElement != null)
            {
                if (move_Wrap != wrapXL)
                {
                    return;
                }
                var pCanvas = e.GetPosition(canvas3);


                double gridleft = Common.ConvertToDouble(wrapXL.GetValue(Canvas.LeftProperty));

                if (gridleft == 0 && pCanvas.X - targetPoint.X > 0)
                {
                    return;
                }

                wrapXL.SetValue(Canvas.LeftProperty, pCanvas.X - targetPoint.X > 0 ? 0 : pCanvas.X - targetPoint.X);
            }
        }

        private void canvas3_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            double gridleft = Convert.ToDouble(wrapXL.GetValue(Canvas.LeftProperty));
            double gridw = wrapXL.ActualWidth;
            double vieww = canvas3.ActualWidth;
            if (gridleft > 0)
            {
                wrapXL.SetValue(Canvas.LeftProperty, 0d);
            }
            if (vieww + (Math.Abs(gridleft)) > gridw)
            {
                wrapXL.SetValue(Canvas.LeftProperty, vieww - gridw);
            }
        }






        private void canvas3_1_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            targetElement = Mouse.DirectlyOver as UIElement;
            if (targetElement != null)
            {
                move_Wrap = wrapXL_1;
                targetPoint = e.GetPosition(wrapXL_1);
            }
        }

        private void canvas3_1_PreviewMouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed && targetElement != null)
            {
                if (move_Wrap != wrapXL_1)
                {
                    return;
                }
                var pCanvas = e.GetPosition(canvas3_1);


                double gridleft = Common.ConvertToDouble(wrapXL_1.GetValue(Canvas.LeftProperty));

                if (gridleft == 0 && pCanvas.X - targetPoint.X > 0)
                {
                    return;
                }

                wrapXL_1.SetValue(Canvas.LeftProperty, pCanvas.X - targetPoint.X > 0 ? 0 : pCanvas.X - targetPoint.X);
            }
        }

        private void canvas3_1_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            double gridleft = Convert.ToDouble(wrapXL_1.GetValue(Canvas.LeftProperty));
            double gridw = wrapXL_1.ActualWidth;
            double vieww = canvas3_1.ActualWidth;
            if (gridleft > 0)
            {
                wrapXL_1.SetValue(Canvas.LeftProperty, 0d);
            }
            if (vieww + (Math.Abs(gridleft)) > gridw)
            {
                wrapXL_1.SetValue(Canvas.LeftProperty, vieww - gridw);
            }
        }








        private void canvas5_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            targetElement = Mouse.DirectlyOver as UIElement;
            if (targetElement != null)
            {
                move_Wrap = wrapDYZ;
                targetPoint = e.GetPosition(wrapDYZ);
            }
        }

        private void canvas5_PreviewMouseMove(object sender, MouseEventArgs e)
        {
            //if (ResultList.Count <= 84)
            //{
            //    return;
            //}

            if (e.LeftButton == MouseButtonState.Pressed && targetElement != null)
            {
                if (move_Wrap != wrapDYZ)
                {
                    return;
                }
                var pCanvas = e.GetPosition(canvas5);

                double gridleft = Common.ConvertToDouble(wrapDYZ.GetValue(Canvas.LeftProperty));

                if (gridleft == 0 && pCanvas.X - targetPoint.X > 0)
                {
                    return;
                }

                //MessageBox.Show(gridleft.ToString());

                wrapDYZ.SetValue(Canvas.LeftProperty, pCanvas.X - targetPoint.X > 0 ? 0 : pCanvas.X - targetPoint.X);

            }
        }

        private void canvas5_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            //if (ResultList.Count <= 84)
            //{
            //    return;
            //}

            double gridleft = Convert.ToDouble(wrapDYZ.GetValue(Canvas.LeftProperty));
            double gridw = wrapDYZ.ActualWidth;
            double vieww = canvas5.ActualWidth;
            if (gridleft > 0)
            {
                wrapDYZ.SetValue(Canvas.LeftProperty, 0d);
            }
            if (vieww + (Math.Abs(gridleft)) > gridw)
            {
                wrapDYZ.SetValue(Canvas.LeftProperty, vieww - gridw);
            }
        }
        #endregion

        public void ClearData()
        {
            resultCount[ResultEnum.Zhuang] = 0;
            resultCount[ResultEnum.He] = 0;
            resultCount[ResultEnum.Xian] = 0;
            resultCount[ResultEnum.ZhuangDui] = 0;
            resultCount[ResultEnum.XianDui] = 0;
            resultCount[ResultEnum.XingYun6] = 0;
            resultCount[ResultEnum.Dragon7] = 0;
            resultCount[ResultEnum.Bear8] = 0;

            SetTongJiContent();


            lblPuShu.Content = "0";


            wrapResult.Children.Clear();
            wrapDL.Children.Clear();
            wrapDYZ.Children.Clear();
            wrapXL.Children.Clear();
            wrapXL_1.Children.Clear();
            wrapXQL.Children.Clear();
            wrapSXL.Children.Clear();
            TaiWanList.Clear();



            Point point = wrapResult.TranslatePoint(new Point(0, 0), (UIElement)canvas);
            if (point.X < 0)
            {
                double b = Math.Abs(point.X);
                wrapResult.SetValue(Canvas.LeftProperty, point.X + b);
            }


            point = wrapDL.TranslatePoint(new Point(0, 0), (UIElement)canvas1);
            if (point.X < 0)
            {
                double b = Math.Abs(point.X);
                wrapDL.SetValue(Canvas.LeftProperty, point.X + b);
            }


            point = wrapXL.TranslatePoint(new Point(0, 0), (UIElement)canvas3);
            if (point.X < 0)
            {
                double b = Math.Abs(point.X);
                wrapXL.SetValue(Canvas.LeftProperty, point.X + b);
            }


            point = wrapXL_1.TranslatePoint(new Point(0, 0), (UIElement)canvas3_1);
            if (point.X < 0)
            {
                double b = Math.Abs(point.X);
                wrapXL_1.SetValue(Canvas.LeftProperty, point.X + b);
            }


            point = wrapDYZ.TranslatePoint(new Point(0, 0), (UIElement)canvas5);
            if (point.X < 0)
            {
                double b = Math.Abs(point.X);
                wrapDYZ.SetValue(Canvas.LeftProperty, point.X + b);
            }


            point = wrapXQL.TranslatePoint(new Point(0, 0), (UIElement)canvas2);
            if (point.X < 0)
            {
                double b = Math.Abs(point.X);
                wrapXQL.SetValue(Canvas.LeftProperty, point.X + b);
            }


            point = wrapSXL.TranslatePoint(new Point(0, 0), (UIElement)canvas4);
            if (point.X < 0)
            {
                double b = Math.Abs(point.X);
                wrapSXL.SetValue(Canvas.LeftProperty, point.X + b);
            }
            //wrapSXL.Children.Clear();


            ResultList.Clear();
            lblzwl_dl.Background = new ImageBrush();
            lblzwl_xl.Background = new ImageBrush();
            lblzwl_xql.Background = new ImageBrush();
            lblxwl_dl.Background = new ImageBrush();
            lblxwl_xl.Background = new ImageBrush();
            lblxwl_xql.Background = new ImageBrush();


            DaLuListNew.Clear();
            DaLuListNew_Hidden.Clear();


            lastResult = ""; ;
            lastResult_Hidden = ""; ;
            lastcolumn = 0;
            lastcolumn_Hidden = 0;
            lastrow = 0;
            lastrow_Hidden = 0;
            isFirstHe = false;
            isFirstHe_Hidden = false;
            lianxu = 0;
            lianxu_Hidden = 0;
            realColumn = 0;
            realColumn_Hidden = 0;
            isHengyi = false;

            DaYanZiList.Clear();
            lastDaYanZiColumn = 0;
            lastDayanziResult = "";
            lastDaYanZiRow = 0;
            lianxuDaYanZi = 0;

            XiaoLuList.Clear();
            lastXiaoLuColumn = 0;
            lastXiaoLuResult = "";
            lastXiaoLuRow = 0;
            lianxuXiaoLu = 0;

            XQLuList.Clear();
            lastXQLuColumn = 0;
            lastXQLuResult = "";
            lastXQLuRow = 0;
            lianxuXQLu = 0;

            //TaiWanList.Clear();
            allList.Clear();
        }


        private void CheXiao()
        {
            int result = new Bussiness().DeleteResult(bootsNumber, inningsNumber);

            if (result > 0)
            {
                inningsNumber--;
                new Bussiness().UpdateConfig(bootsNumber, inningsNumber);

                ClearData();

                init();


                if (language == 0)
                {
                    MessageBox.Show("撤销成功");
                }
                else
                {
                    MessageBox.Show("Revoke successful");
                }
            }
        }



        /// <summary>
        /// 通过name查找子控件
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="obj"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        public T GetChildObject<T>(DependencyObject obj, string name) where T : FrameworkElement
        {
            DependencyObject child = null;
            T grandChild = null;

            for (int i = 0; i <= VisualTreeHelper.GetChildrenCount(obj) - 1; i++)
            {
                child = VisualTreeHelper.GetChild(obj, i);

                if (child is T && (((T)child).Name == name | string.IsNullOrEmpty(name)))
                {
                    return (T)child;
                }
                else
                {
                    grandChild = GetChildObject<T>(child, name);
                    if (grandChild != null)
                        return grandChild;
                }
            }
            return null;
        }


        /// <summary>
        /// 将数字结果转化为中文结果
        /// </summary>
        /// <param name="InitResult"></param>
        /// <returns></returns>
        private string ChangResult(string InitResult)
        {
            string resultCn = "," + InitResult + ",";
            string result = "";
            string pairResult = "";

            if (resultCn.IndexOf(",6,") >= 0)
            {
                result += "Double Tie";
            }
            else
            {
                if (resultCn.IndexOf(",1,") >= 0)
                {
                    result += "Banker";
                }
                else if (resultCn.IndexOf(",2,") >= 0)
                {
                    result += "Player";
                }
                else if (resultCn.IndexOf(",3,") >= 0)
                {
                    result += "Tie";
                }


                if (resultCn.IndexOf(",4,") >= 0)
                {
                    pairResult += " + Banker Pair";
                }

                if (resultCn.IndexOf(",5,") >= 0)
                {
                    pairResult += " + Player Pair";
                }
            }
            return result + pairResult;
        }


        private void openResult(string result, int type = 0)
        {
            //wrapResultBig.Visibility = Visibility.Hidden;
            if (bootsNumber == 0)
            {
                if (language == 0)
                {
                    MessageBox.Show("请先开靴");
                }
                else
                {
                    MessageBox.Show("Please new start first");
                }
                return;
            }

            string tempResult = "," + result + ",";

            string resultCn = ChangResult(result);

            //if (MessageBoxResult.Cancel == MessageBox.Show("The Result Is：" + resultCn + ",Are You Sure?", "Submit Sure", MessageBoxButton.OKCancel, MessageBoxImage.Question, MessageBoxResult.OK))
            //{
            //    //MessageBox.Show("Cancel");
            //    return;
            //}

            int dianShu = -1;
            int jiYing = 0;

            Dictionary<int, PuKeEntity> bankerDic = null;
            Dictionary<int, PuKeEntity> playerDic = null;
            if (type == 1)
            {
                bankerDic = new Dictionary<int, PuKeEntity>(t_b);
                playerDic = new Dictionary<int, PuKeEntity>(t_p);
                int z_ds = GetDianShu(bankerDic);
                int x_ds = GetDianShu(playerDic);

                if (CheckResult(ResultEnum.Zhuang, result))
                {
                    dianShu = z_ds;
                    b6 = 0;
                    l7 = 0;
                    if (z_ds == 6)
                    {
                        b6 = 1;
                    }
                    else if (z_ds == 7)
                    {
                        if (bankerDic.Count == 3)
                        {
                            l7 = 1;
                        }
                        else
                        {
                            dianShu = 77;
                        }
                    }
                }
                else if (CheckResult(ResultEnum.Xian, result))
                {
                    dianShu = x_ds;
                    x8 = 0;
                    if (x_ds == 8)
                    {
                        if (playerDic.Count == 3)
                        {
                            x8 = 1;
                        }
                        else
                        {
                            dianShu = 88;
                        }
                    }
                }
                else
                {
                    dianShu = x_ds;
                }
            }
            else
            {
                if (CheckResult(ResultEnum.Zhuang, result))
                {
                    if (b6 == 1)
                    {
                        dianShu = 6;
                    }
                    else if (l7 == 1)
                    {
                        dianShu = 7;
                    }
                }
                else if (CheckResult(ResultEnum.Xian, result))
                {
                    if (x8 == 1)
                    {
                        dianShu = 8;
                    }
                }

                jiYing = jy;
            }

            int r = new Bussiness().AddResult(result, bootsNumber, inningsNumber + 1, dianShu, jiYing);
            if (r > 0)
            {
                if (banben == 0)
                {
                    SetResultBig(result, b6, l7, x8, bankerDic, playerDic);
                }


                ResultInfo ri = new ResultInfo();

                ri.Result = result;
                ri.BootsNumber = bootsNumber;
                ri.InningsNumber = inningsNumber + 1;

                ResultList.Add(ri);

                ThreadStart ts = new ThreadStart(() =>
                {
                    {
                        PlayResult(result, dianShu);
                    }
                });

                Thread t = new Thread(ts);
                t.IsBackground = true;
                t.Start();



                new Bussiness().NewGames(inningsNumber + 1);
                inningsNumber++;
                lblPuShu.Content = inningsNumber;

                SetResultCount(result, dianShu, jiYing);

                SetTongJiContent();




                int index = 0;

                if (DaLuListNew != null && DaLuListNew.Count > 0)
                {
                    index = 100;
                }

                string url = "";
                loadResult1Single(result, dianShu, ref url);

                loadDaLuList(DaLuListNew, jiYing, dianShu, result, index, ref isFirstHe, ref lastResult, ref lastcolumn, ref lastrow, ref lianxu, ref realColumn);
                loadDaLuList_Hidden(DaLuListNew_Hidden, result, index, ref isFirstHe_Hidden, ref lastResult_Hidden, ref lastcolumn_Hidden, ref lastrow_Hidden, ref lianxu_Hidden, ref realColumn_Hidden);
                DaLuEntity dalu = DaLuListNew[lastcolumn].List[lastrow];
                DaLuEntity dalu_Hidden = DaLuListNew_Hidden[lastcolumn_Hidden].List[lastrow_Hidden];

                GetDaLuPic(dalu);






                Label label = GetChildObject<Label>(wrapDL, "lbl" + lastcolumn + "_" + lastrow);

                if (label == null)
                {
                    for (int i = 0; i <= 5; i++)
                    {
                        Label l = new Label();

                        l.Name = "lbl" + lastcolumn.ToString() + "_" + i.ToString();
                        l.Height = 42;
                        l.Width = 42;
                        l.FontSize = 22;
                        l.FontWeight = FontWeights.Bold;
                        l.HorizontalContentAlignment = System.Windows.HorizontalAlignment.Center;
                        l.VerticalContentAlignment = VerticalAlignment.Center;
                        //l.Foreground = new SolidColorBrush(Color.FromRgb(0, 132, 38));
                        //l.Foreground = new SolidColorBrush(Color.FromRgb(8, 214, 42));
                        l.Padding = new Thickness(0, 0, 0, 0);
                        if (lastcolumn == 0)
                        {
                            if (i == 0)
                            {
                                l.Margin = new Thickness(0, 0, 0, 0);
                            }
                            else
                            {
                                l.Margin = new Thickness(0, 1, 0, 0);
                            }
                        }
                        else
                        {
                            if (i == 0)
                            {
                                l.Margin = new Thickness(1, 0, 0, 0);
                            }
                            else
                            {
                                l.Margin = new Thickness(1, 1, 0, 0);
                            }
                        }

                        wrapDL.Children.Add(l);
                    }
                }

                label = GetChildObject<Label>(wrapDL, "lbl" + lastcolumn + "_" + lastrow);

                if (string.IsNullOrEmpty(DaLuListNew[lastcolumn].List[lastrow].Url) == false)
                {
                    if (DaLuListNew[lastcolumn].List[lastrow].Times >= 1)
                    {
                        label.Content = DaLuListNew[lastcolumn].List[lastrow].Times.ToString();
                        string imgUrl = "";
                        //string imgUrl = DaLuListNew[lastcolumn].List[lastrow].Url.Replace(".png", "") + "_h.png";

                        imgUrl = DaLuListNew[lastcolumn].List[lastrow].Url;
                        foreach (string item in DaLuListNew[lastcolumn].List[lastrow].HeList)
                        {
                            if (CheckResult(ResultEnum.ZhuangDui, item))
                            {
                                if (imgUrl.IndexOf("zd") < 0)
                                {
                                    if (imgUrl.IndexOf("xd") >= 0)
                                    {
                                        imgUrl = imgUrl.Replace("_xd_", "_zdxd_");
                                    }
                                    else
                                    {
                                        imgUrl = imgUrl.Replace("_b", "_zd_b");
                                    }
                                }
                            }

                            if (CheckResult(ResultEnum.XianDui, item))
                            {
                                if (imgUrl.IndexOf("xd") < 0)
                                {
                                    if (imgUrl.IndexOf("zd") >= 0)
                                    {
                                        imgUrl = imgUrl.Replace("_zd_", "_zdxd_");
                                    }
                                    else
                                    {
                                        imgUrl = imgUrl.Replace("_b", "_xd_b");
                                    }
                                }
                            }
                        }


                        DaLuListNew[lastcolumn].List[lastrow].Url = imgUrl;
                        imgUrl = imgUrl.Replace(".png", "_h.png");

                        label.Background = new ImageBrush
                        {
                            ImageSource = new BitmapImage(new Uri(imgUrl, UriKind.RelativeOrAbsolute)),
                            Stretch = Stretch.Uniform
                        };
                    }
                    else
                    {
                        label.Background = new ImageBrush
                        {
                            ImageSource = new BitmapImage(new Uri(DaLuListNew[lastcolumn].List[lastrow].Url, UriKind.RelativeOrAbsolute)),
                            Stretch = Stretch.Uniform
                        };
                    }
                }
                else
                {
                    label.Content = DaLuListNew[lastcolumn].List[lastrow].Times.ToString();
                    string imgUrl = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/r_h_t.png";
                    label.Background = new ImageBrush
                    {
                        ImageSource = new BitmapImage(new Uri(imgUrl, UriKind.RelativeOrAbsolute)),
                        Stretch = Stretch.Uniform
                    };
                }


                loadTaiWanList(result);


                if (CheckResult(ResultEnum.He, result) == false)
                {
                    allList.Add(dalu_Hidden);

                    int row = lastDaYanZiRow, column = lastDaYanZiColumn;
                    if (realColumn_Hidden > 1 || (realColumn_Hidden == 1 && lastrow_Hidden >= 1))
                    {
                        loadCommonDicSingle(DaLuListNew_Hidden, dalu_Hidden.RealColumn, 1, 1, dalu_Hidden.RealRow, 1, DaYanZiList, ref lastDayanziResult, ref lastDaYanZiRow, ref lastDaYanZiColumn, ref lianxuDaYanZi, ref row, ref column, allList);

                        Label lblDyz = GetChildObject<Label>(wrapDYZ, "lbl_dyz_" + lastDaYanZiColumn + "_" + lastDaYanZiRow);

                        if (lblDyz == null)
                        {
                            for (int i = 0; i <= 5; i++)
                            {
                                Label l = new Label();

                                l.Name = "lbl_dyz_" + lastDaYanZiColumn.ToString() + "_" + i.ToString();

                                l.Height = 21;
                                l.Width = 21;

                                if (lastDaYanZiColumn == 0 || lastDaYanZiColumn % 2 == 1)
                                {
                                    if (i == 0 || i % 2 == 1)
                                    {
                                        l.Margin = new Thickness(0, 0, 0, 0);
                                    }
                                    else
                                    {
                                        l.Margin = new Thickness(0, 1, 0, 0);
                                    }
                                }
                                else
                                {
                                    if (i == 0 || i % 2 == 1)
                                    {
                                        l.Margin = new Thickness(1, 0, 0, 0);
                                    }
                                    else
                                    {
                                        l.Margin = new Thickness(1, 1, 0, 0);
                                    }
                                }

                                wrapDYZ.Children.Add(l);
                            }

                        }


                        if (DaYanZiList.ContainsKey(lastDaYanZiColumn) && DaYanZiList[lastDaYanZiColumn].List.ContainsKey(lastDaYanZiRow))
                        {
                            lblDyz = GetChildObject<Label>(wrapDYZ, "lbl_dyz_" + lastDaYanZiColumn + "_" + lastDaYanZiRow);

                            lblDyz.Background = new ImageBrush
                            {
                                ImageSource = new BitmapImage(new Uri(DaYanZiList[lastDaYanZiColumn].List[lastDaYanZiRow].Url, UriKind.RelativeOrAbsolute)),
                                Stretch = Stretch.Uniform
                            };
                        }
                    }






                    row = lastXiaoLuRow;
                    column = lastXiaoLuColumn;
                    if (realColumn_Hidden > 2 || (realColumn_Hidden == 2 && lastrow_Hidden >= 1))
                    {
                        loadCommonDicSingle(DaLuListNew_Hidden, dalu_Hidden.RealColumn, 1, 2, dalu_Hidden.RealRow, 2, XiaoLuList, ref lastXiaoLuResult, ref lastXiaoLuRow, ref lastXiaoLuColumn, ref lianxuXiaoLu, ref row, ref column, allList);

                        Label lblxl = GetChildObject<Label>(wrapXL, "lbl_xl_" + lastXiaoLuColumn + "_" + lastXiaoLuRow);

                        if (lblxl == null)
                        {
                            for (int i = 0; i <= 5; i++)
                            {
                                Label l = new Label();
                                l.Name = "lbl_xl_" + lastXiaoLuColumn.ToString() + "_" + i.ToString();
                                l.Height = 21;
                                l.Width = 21;

                                if (lastXiaoLuColumn == 0 || lastXiaoLuColumn % 2 == 1)
                                {
                                    if (i == 0 || i % 2 == 1)
                                    {
                                        l.Margin = new Thickness(0, 0, 0, 0);
                                    }
                                    else
                                    {
                                        l.Margin = new Thickness(0, 1, 0, 0);
                                    }
                                }
                                else
                                {
                                    if (i == 0 || i % 2 == 1)
                                    {
                                        l.Margin = new Thickness(1, 0, 0, 0);
                                    }
                                    else
                                    {
                                        l.Margin = new Thickness(1, 1, 0, 0);
                                    }
                                }

                                wrapXL.Children.Add(l);
                            }

                            for (int i = 0; i <= 5; i++)
                            {
                                Label l = new Label();
                                l.Name = "lbl_xl_H_" + lastXiaoLuColumn.ToString() + "_" + i.ToString();
                                l.Height = 21;
                                l.Width = 21;

                                if (lastXiaoLuColumn == 0 || lastXiaoLuColumn % 2 == 1)
                                {
                                    if (i == 0 || i % 2 == 1)
                                    {
                                        l.Margin = new Thickness(0, 0, 0, 0);
                                    }
                                    else
                                    {
                                        l.Margin = new Thickness(0, 1, 0, 0);
                                    }
                                }
                                else
                                {
                                    if (i == 0 || i % 2 == 1)
                                    {
                                        l.Margin = new Thickness(1, 0, 0, 0);
                                    }
                                    else
                                    {
                                        l.Margin = new Thickness(1, 1, 0, 0);
                                    }
                                }

                                wrapXL_1.Children.Add(l);
                            }
                        }


                        if (XiaoLuList.ContainsKey(lastXiaoLuColumn) && XiaoLuList[lastXiaoLuColumn].List.ContainsKey(lastXiaoLuRow))
                        {
                            lblxl = GetChildObject<Label>(wrapXL, "lbl_xl_" + lastXiaoLuColumn + "_" + lastXiaoLuRow);

                            lblxl.Background = new ImageBrush
                            {
                                ImageSource = new BitmapImage(new Uri(XiaoLuList[lastXiaoLuColumn].List[lastXiaoLuRow].Url, UriKind.RelativeOrAbsolute)),
                                Stretch = Stretch.Uniform
                            };

                            lblxl = GetChildObject<Label>(wrapXL_1, "lbl_xl_H_" + lastXiaoLuColumn + "_" + lastXiaoLuRow);

                            lblxl.Background = new ImageBrush
                            {
                                ImageSource = new BitmapImage(new Uri(XiaoLuList[lastXiaoLuColumn].List[lastXiaoLuRow].Url, UriKind.RelativeOrAbsolute)),
                                Stretch = Stretch.Uniform
                            };
                        }
                    }





                    row = lastXQLuRow;
                    column = lastXQLuColumn;
                    if (realColumn_Hidden > 3 || (realColumn_Hidden == 3 && lastrow_Hidden >= 1))
                    {
                        loadCommonDicSingle(DaLuListNew_Hidden, dalu_Hidden.RealColumn, 1, 3, dalu_Hidden.RealRow, 3, XQLuList, ref lastXQLuResult, ref lastXQLuRow, ref lastXQLuColumn, ref lianxuXQLu, ref row, ref column, allList);

                        Label lblxq = GetChildObject<Label>(wrapXQL, "lbl_xq_" + lastXQLuColumn + "_" + lastXQLuRow);

                        if (lblxq == null)
                        {
                            for (int i = 0; i <= 5; i++)
                            {
                                Label l = new Label();
                                l.Name = "lbl_xq_" + lastXQLuColumn.ToString() + "_" + i.ToString();
                                l.Height = 21;
                                l.Width = 21;

                                if (lastXQLuColumn == 0 || lastXQLuColumn % 2 == 1)
                                {
                                    if (i == 0 || i % 2 == 1)
                                    {
                                        l.Margin = new Thickness(0, 0, 0, 0);
                                    }
                                    else
                                    {
                                        l.Margin = new Thickness(0, 1, 0, 0);
                                    }
                                }
                                else
                                {
                                    if (i == 0 || i % 2 == 1)
                                    {
                                        l.Margin = new Thickness(1, 0, 0, 0);
                                    }
                                    else
                                    {
                                        l.Margin = new Thickness(1, 1, 0, 0);
                                    }
                                }

                                wrapXQL.Children.Add(l);
                            }

                        }



                        if (XQLuList.ContainsKey(lastXQLuColumn) && XQLuList[lastXQLuColumn].List.ContainsKey(lastXQLuRow))
                        {
                            lblxq = GetChildObject<Label>(wrapXQL, "lbl_xq_" + lastXQLuColumn + "_" + lastXQLuRow);

                            lblxq.Background = new ImageBrush
                            {
                                ImageSource = new BitmapImage(new Uri(XQLuList[lastXQLuColumn].List[lastXQLuRow].Url, UriKind.RelativeOrAbsolute)),
                                Stretch = Stretch.Uniform
                            };
                        }
                    }


                    //loadTaiWanList(result);
                    //Label lblTaiWan = new Label();
                    //lblTaiWan.Height = 14;
                    //lblTaiWan.Width = 14.7;
                    //lblTaiWan.Margin = new Thickness(0, 3, 0, 0);
                    //lblTaiWan.FontSize = 7;
                    //lblTaiWan.FontWeight = FontWeights.Bold;

                    //DaLuEntity model = TaiWanList[TaiWanList.Count - 1];
                    //if (model.Times > 0)
                    //{
                    //    lblTaiWan.Content = model.Times.ToString();
                    //}

                    Label lblTaiWan = GetSXLLabel(TaiWanList.Count - 1, TaiWanList[TaiWanList.Count - 1]);
                    if (lblTaiWan != null)
                    {
                        wrapSXL.Children.Add(lblTaiWan);
                    }
                }
                else
                {
                    if (wrapSXL.Children.Count > 0)
                    {
                        Label lblTaiWan = (Label)wrapSXL.Children[wrapSXL.Children.Count - 1];
                        lblTaiWan.Content = TaiWanList[TaiWanList.Count - 1].Times;
                    }
                }




                if (ResultList.Count > 96)
                {
                    Point point = wrapResult.TranslatePoint(new Point(0, 0), (UIElement)canvas);
                    int count = ResultList.Count - 96;
                    int len = (count / 6) + 1;

                    if (Math.Abs(point.X) != 54 * len)
                    {
                        wrapResult.SetValue(Canvas.LeftProperty, point.X - 54);
                    }
                }

                if (lastcolumn >= 42)
                {
                    Point point = wrapDL.TranslatePoint(new Point(0, 0), (UIElement)canvas1);
                    int len = lastcolumn - 42 + 1;

                    if (Math.Abs(point.X) < 42 * len)
                    {
                        wrapDL.SetValue(Canvas.LeftProperty, point.X - 42);
                    }
                }

                if (lastXiaoLuColumn >= 42)
                {
                    Point point = wrapXL.TranslatePoint(new Point(0, 0), (UIElement)canvas3);
                    int len = Common.ConvertToInt(Math.Ceiling(lastXiaoLuColumn / 2.0)) - 21 + 1;

                    if (Math.Abs(point.X) < 42 * len)
                    {
                        wrapXL.SetValue(Canvas.LeftProperty, point.X - 42);
                    }
                }

                if (lastXiaoLuColumn >= 84)
                {
                    Point point = wrapXL_1.TranslatePoint(new Point(0, 0), (UIElement)canvas3_1);
                    int len = Common.ConvertToInt(Math.Ceiling(lastXiaoLuColumn / 2.0)) - 21 + 1;

                    if (Math.Abs(point.X) < 84 * len)
                    {
                        wrapXL_1.SetValue(Canvas.LeftProperty, point.X - 84);
                    }
                }

                if (lastDaYanZiColumn >= 42)
                {
                    Point point = wrapDYZ.TranslatePoint(new Point(0, 0), (UIElement)canvas5);
                    int len = Common.ConvertToInt(Math.Ceiling(lastDaYanZiColumn / 2.0)) - 21 + 1;

                    if (Math.Abs(point.X) < 42 * len)
                    {
                        wrapDYZ.SetValue(Canvas.LeftProperty, point.X - 42);
                    }
                }

                if (lastXQLuColumn >= 38)
                {
                    Point point = wrapXQL.TranslatePoint(new Point(0, 0), (UIElement)canvas2);
                    int len = Common.ConvertToInt(Math.Ceiling(lastXQLuColumn / 2.0)) - 19 + 1;

                    if (Math.Abs(point.X) < 42 * len)
                    {
                        wrapXQL.SetValue(Canvas.LeftProperty, point.X - 42);
                    }
                }

                if (TaiWanList.Count >= 57)
                {
                    Point point = wrapSXL.TranslatePoint(new Point(0, 0), (UIElement)canvas4);
                    int count = TaiWanList.Count - 57;
                    int len = (count / 3) + 1;

                    if (Math.Abs(point.X) < 43 * len)
                    {
                        wrapSXL.SetValue(Canvas.LeftProperty, point.X - 43);
                    }
                }



                int t_b6 = b6;
                wenlu();
                rr = "";
                r_pair = "";
                jy = 0;
                b6 = 0;
                l7 = 0;
                x8 = 0;



                //PlayerDic.Clear();
                //BankerDic.Clear();

                secList.Clear();
                //rd = new ResultDialog();
                //rd.bootsNumber = bootsNumber;
                //rd.inningsNumber = inningsNumber;
                //rd.WenJianJia = WenJianJia;
                //rd.B6 = t_b6;
                //rd.Owner = this;
                //rd.Init(t_p, t_b, result, dianShu, tanChu, type, isDaLuShowLucky, isResultShowLucky, isDaLuShowLX, isResultShowLX);
                //wrapResultBig.Visibility = Visibility.Hidden;
                //rd.ShowDialog();
                //rd.

                timer_Result.Start();
            }







            //btnZhuang.Background = new ImageBrush(new BitmapImage(new Uri(@"pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/z_s.png")));
            //btnZ_Click = 0;

            //btnXian.Background = new ImageBrush(new BitmapImage(new Uri(@"pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/x_s.png")));
            //btnx_Click = 0;

            //btnHe.Background = new ImageBrush(new BitmapImage(new Uri(@"pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/h_s.png")));
            //btnH_Click = 0;

            //btnZhuangDui.Background = new ImageBrush(new BitmapImage(new Uri(@"pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/zd_s.png")));
            //btnZd_Click = 0;

            //btnXianDui.Background = new ImageBrush(new BitmapImage(new Uri(@"pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/xd_s.png")));
            //btnXd_Click = 0;
        }



        #region 声音
        public void PlaySound(string url)
        {
            while (true)
            {
                if (!player.HasAudio)
                {
                    break;
                }
                else
                {
                    if (player.NaturalDuration == player.Position)
                    {
                        break;
                    }
                }
                Thread.Sleep(500);
            }
            player.Open(new Uri(url, UriKind.Relative));
            player.Play();
        }


        public void PlayResult(string result, int dianshu)
        {
            string s_url1 = "";
            bool isB6 = false;
            if (CheckResult(ResultEnum.Zhuang, result) == true)
            {
                s_url1 = "banker.mp3";
                if ((isResultShowLucky == 1 || isDaLuShowLucky == 1) && dianshu == 6)
                {
                    s_url1 = "b6.mp3";
                    isB6 = true;
                }
                else if ((isResultShowLX == 1 || isDaLuShowLX == 1) && dianshu == 7)
                {
                    s_url1 = "dragon7.mp3";
                    isB6 = true;
                }
            }
            else if (CheckResult(ResultEnum.Xian, result) == true)
            {
                s_url1 = "player.mp3";
                if ((isResultShowLX == 1 || isDaLuShowLX == 1) && dianshu == 8)
                {
                    s_url1 = "panda8.mp3";
                    isB6 = true;
                }
            }
            else if (CheckResult(ResultEnum.He, result) == true)
            {
                s_url1 = "tie.mp3";
            }


            Application.Current.Dispatcher.BeginInvoke(
                DispatcherPriority.Background,
                new Action(() => PlaySound(s_url1))
            );

            if (CheckResult(ResultEnum.ZhuangDui, result))
            {
                Application.Current.Dispatcher.BeginInvoke(
                    DispatcherPriority.Background,
                    new Action(() => PlayPair(isB6, "banker_pair.mp3"))
                );

                isB6 = false;
            }

            if (CheckResult(ResultEnum.XianDui, result))
            {
                Application.Current.Dispatcher.BeginInvoke(
                    DispatcherPriority.Background,
                    new Action(() => PlayPair(isB6, "player_pair.mp3"))
                );
            }
        }

        public void PlayPair(bool isB6, string url)
        {
            if (isB6 == true)
            {
                Thread.Sleep(2000);
            }
            else
            {
                Thread.Sleep(1000);
            }

            PlaySound(url);
        }
        #endregion

        public void SetDaLuDianShu(int dianShu)
        {
            Label label = GetChildObject<Label>(wrapDL, "lbl" + lastcolumn + "_" + lastrow);
            DaLuListNew[lastcolumn].List[lastrow].DianShu = dianShu;

            if (isDaLuShowLucky == 1 && (CheckResult(ResultEnum.Zhuang, DaLuListNew[lastcolumn].List[lastrow].Result) && DaLuListNew[lastcolumn].List[lastrow].DianShu == 6))
            {
                if (CheckResult(ResultEnum.ZhuangDui, DaLuListNew[lastcolumn].List[lastrow].Result) && CheckResult(ResultEnum.XianDui, DaLuListNew[lastcolumn].List[lastrow].Result))
                {
                    DaLuListNew[lastcolumn].List[lastrow].Url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/d_z6_zdxd_b.png";
                }
                else if (CheckResult(ResultEnum.ZhuangDui, DaLuListNew[lastcolumn].List[lastrow].Result))
                {
                    DaLuListNew[lastcolumn].List[lastrow].Url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/d_z6_zd_b.png";
                }
                else if (CheckResult(ResultEnum.ZhuangDui, DaLuListNew[lastcolumn].List[lastrow].Result))
                {
                    DaLuListNew[lastcolumn].List[lastrow].Url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/d_z6_xd_b.png";
                }
                else
                {
                    DaLuListNew[lastcolumn].List[lastrow].Url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/d_z6_b.png";
                }

                label.Background = new ImageBrush
                {
                    ImageSource = new BitmapImage(new Uri(DaLuListNew[lastcolumn].List[lastrow].Url, UriKind.RelativeOrAbsolute)),
                    Stretch = Stretch.Uniform
                };
            }
            else
            {
                if (CheckResult(ResultEnum.Zhuang, DaLuListNew[lastcolumn].List[lastrow].Result))
                {
                    label.Foreground = new SolidColorBrush(Color.FromRgb(213, 7, 7));
                }
                else if (CheckResult(ResultEnum.Xian, DaLuListNew[lastcolumn].List[lastrow].Result))
                {
                    label.Foreground = new SolidColorBrush(Color.FromRgb(15, 57, 193));
                }
                else
                {
                    label.Foreground = new SolidColorBrush(Color.FromRgb(8, 214, 42));
                }

                label.Content = DaLuListNew[lastcolumn].List[lastrow].DianShu.ToString();
            }
        }

        private void InitWenLu()
        {
            string z_dyzUrl = "";
            string z_xlUrl = "";
            string z_xqlUrl = "";
            getWenLuPic("1", ref z_dyzUrl, ref z_xlUrl, ref z_xqlUrl);


            string x_dyzUrl = "";
            string x_xlUrl = "";
            string x_xqlUrl = "";
            getWenLuPic("2", ref x_dyzUrl, ref x_xlUrl, ref x_xqlUrl);

            Dispatcher.Invoke(() => InitWenLuUI(z_dyzUrl, x_dyzUrl, z_xlUrl, x_xlUrl, z_xqlUrl, x_xqlUrl));
        }

        private void InitWenLuUI(string z_dyzUrl, string x_dyzUrl, string z_xlUrl, string x_xlUrl, string z_xqlUrl, string x_xqlUrl)
        {
            if (z_dyzUrl != "" && x_dyzUrl != "")
            {
                lblzwl_dl.Background = new ImageBrush
                {
                    ImageSource = new BitmapImage(new Uri(z_dyzUrl, UriKind.RelativeOrAbsolute)),
                    Stretch = Stretch.Uniform
                };

                lblxwl_dl.Background = new ImageBrush
                {
                    ImageSource = new BitmapImage(new Uri(x_dyzUrl, UriKind.RelativeOrAbsolute)),
                    Stretch = Stretch.Uniform
                };
            }

            if (z_xlUrl != "" && x_xlUrl != "")
            {
                lblzwl_xl.Background = new ImageBrush
                {
                    ImageSource = new BitmapImage(new Uri(z_xlUrl, UriKind.RelativeOrAbsolute)),
                    Stretch = Stretch.Uniform
                };

                lblxwl_xl.Background = new ImageBrush
                {
                    ImageSource = new BitmapImage(new Uri(x_xlUrl, UriKind.RelativeOrAbsolute)),
                    Stretch = Stretch.Uniform
                };
            }

            if (z_xqlUrl != "" && x_xqlUrl != "")
            {
                lblzwl_xql.Background = new ImageBrush
                {
                    ImageSource = new BitmapImage(new Uri(z_xqlUrl, UriKind.RelativeOrAbsolute)),
                    Stretch = Stretch.Uniform
                };

                lblxwl_xql.Background = new ImageBrush
                {
                    ImageSource = new BitmapImage(new Uri(x_xqlUrl, UriKind.RelativeOrAbsolute)),
                    Stretch = Stretch.Uniform
                };
            }
        }

        private void wenlu()
        {
            Task.Run(() => InitWenLu());
        }

        private List<DaLuEntity> Copy(List<DaLuEntity> list)
        {
            List<DaLuEntity> newList = new List<DaLuEntity>();

            if (list.Count == 0)
            {
                return newList;
            }


            foreach (DaLuEntity item in list)
            {
                DaLuEntity temp = new DaLuEntity();
                temp.row = item.row;
                temp.RealRow = item.RealRow;
                temp.Column = item.Column;
                temp.Result = item.Result;
                temp.Url = item.Url;
                temp.Times = item.Times;
                temp.RealColumn = item.RealColumn;

                newList.Add(temp);
            }

            return newList;
        }

        private Dictionary<int, LuZhiEntity> Copy(Dictionary<int, LuZhiEntity> list)
        {
            Dictionary<int, LuZhiEntity> newList = new Dictionary<int, LuZhiEntity>();

            if (list.Count == 0)
            {
                return newList;
            }


            foreach (int key in list.Keys)
            {
                LuZhiEntity model = new LuZhiEntity();
                model.Column = list[key].Column;
                model.Count = list[key].Count;
                model.List = new Dictionary<int, DaLuEntity>();

                if (list[key].List.Count > 0)
                {
                    foreach (int item in list[key].List.Keys)
                    {
                        DaLuEntity temp = new DaLuEntity();
                        temp.row = list[key].List[item].row;
                        temp.RealRow = list[key].List[item].RealRow;
                        temp.Column = list[key].List[item].Column;
                        temp.Result = list[key].List[item].Result;
                        temp.Url = list[key].List[item].Url;
                        temp.Times = list[key].List[item].Times;
                        temp.RealColumn = list[key].List[item].RealColumn;

                        model.List.Add(item, temp);
                    }
                }

                newList.Add(key, model);
            }

            return newList;
        }

        private void getWenLuPic(string result, ref string dyzUrl, ref string xlUrl, ref string xqlUrl)
        {
            int index = 0;

            if (DaLuListNew_Hidden != null && DaLuListNew_Hidden.Count > 0)
            {
                index = 100;
            }

            Dictionary<int, LuZhiEntity> copy_DaLuList = Copy(DaLuListNew_Hidden);

            bool temp_isFirstHe = isFirstHe;
            string temp_lastResult = lastResult_Hidden;
            int temp_lastcolumn = lastcolumn_Hidden;
            int temp_lastrow = lastrow_Hidden;
            int temp_lianxu = lianxu_Hidden;
            int temp_realColumn = realColumn_Hidden;
            loadDaLuList_Hidden(copy_DaLuList, result, index, ref temp_isFirstHe, ref temp_lastResult, ref temp_lastcolumn, ref temp_lastrow, ref temp_lianxu, ref temp_realColumn);
            DaLuEntity dalu = copy_DaLuList[temp_lastcolumn].List[temp_lastrow];


            List<DaLuEntity> t_allList = Copy(allList);
            t_allList.Add(dalu);

            int row = lastDaYanZiRow, column = lastDaYanZiColumn;
            if (temp_lastcolumn > 1 || (temp_lastcolumn == 1 && temp_lastrow >= 1))
            {
                Dictionary<int, LuZhiEntity> t_DaYanZiList = Copy(DaYanZiList);
                string t_lastDayanziResult = lastDayanziResult;
                int t_lastDaYanZiRow = lastDaYanZiRow;
                int t_lastDaYanZiColumn = lastDaYanZiColumn;
                int t_lianxuDaYanZi = lianxuDaYanZi;

                loadCommonDicSingle(copy_DaLuList, dalu.RealColumn, 1, 1, dalu.RealRow, 1, t_DaYanZiList, ref t_lastDayanziResult, ref t_lastDaYanZiRow, ref t_lastDaYanZiColumn, ref t_lianxuDaYanZi, ref row, ref column, t_allList);


                dyzUrl = t_DaYanZiList[t_lastDaYanZiColumn].List[t_lastDaYanZiRow].Url;
            }






            row = lastXiaoLuRow;
            column = lastXiaoLuColumn;
            if (temp_lastcolumn > 2 || (temp_lastcolumn == 2 && temp_lastrow >= 1))
            {
                Dictionary<int, LuZhiEntity> t_XiaoLuList = Copy(XiaoLuList);
                string t_lastXiaoLuResult = lastXiaoLuResult;
                int t_lastXiaoLuRow = lastXiaoLuRow;
                int t_lastXiaoLuColumn = lastXiaoLuColumn;
                int t_lianxuXiaoLu = lianxuXiaoLu;

                loadCommonDicSingle(copy_DaLuList, dalu.RealColumn, 1, 2, dalu.RealRow, 2, t_XiaoLuList, ref t_lastXiaoLuResult, ref t_lastXiaoLuRow, ref t_lastXiaoLuColumn, ref t_lianxuXiaoLu, ref row, ref column, t_allList);

                xlUrl = t_XiaoLuList[t_lastXiaoLuColumn].List[t_lastXiaoLuRow].Url;
            }





            row = lastXQLuRow;
            column = lastXQLuColumn;
            if (temp_lastcolumn > 3 || (temp_lastcolumn == 3 && temp_lastrow >= 1))
            {
                Dictionary<int, LuZhiEntity> t_XQLuList = Copy(XQLuList);
                string t_lastXQLuResult = lastXQLuResult;
                int t_lastXQLuRow = lastXQLuRow;
                int t_lastXQLuColumn = lastXQLuColumn;
                int t_lianxuXQLu = lianxuXQLu;

                loadCommonDicSingle(copy_DaLuList, dalu.RealColumn, 1, 3, dalu.RealRow, 3, t_XQLuList, ref t_lastXQLuResult, ref t_lastXQLuRow, ref t_lastXQLuColumn, ref t_lianxuXQLu, ref row, ref column, t_allList);

                xqlUrl = t_XQLuList[t_lastXQLuColumn].List[t_lastXQLuRow].Url;
            }
        }

        private void btnJieTu_Click(object sender, RoutedEventArgs e)
        {
            int width = Common.ConvertToInt(this.Width);
            int height = Common.ConvertToInt(this.Height);
            int left = Common.ConvertToInt(this.Left);
            int top = Common.ConvertToInt(this.Top);

            System.Drawing.Bitmap image = new System.Drawing.Bitmap(width, height);//初始化一个相同大小的窗口
            System.Drawing.Graphics g = System.Drawing.Graphics.FromImage(image);
            g.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;//高质量
            g.CopyFromScreen(left, top, 0, 0, new System.Drawing.Size(width, height));//截屏
            image.Save("a.jpg", System.Drawing.Imaging.ImageFormat.Jpeg);//保存为图片
            Clipboard.SetImage(ToBitmapSource(image));//保存到Clipboard中

            if (language == 0)
            {
                MessageBox.Show("截图成功");
            }
            else
            {
                MessageBox.Show("Screenshot successful");
            }
        }

        [DllImport("gdi32")]
        static extern int DeleteObject(IntPtr o);
        private BitmapSource ToBitmapSource(System.Drawing.Bitmap bitmap)
        {
            IntPtr ip = bitmap.GetHbitmap();
            BitmapSource bitmapSource = System.Windows.Interop.Imaging.CreateBitmapSourceFromHBitmap(
                ip, IntPtr.Zero, Int32Rect.Empty,
                System.Windows.Media.Imaging.BitmapSizeOptions.FromEmptyOptions());
            DeleteObject(ip);//释放对象
            return bitmapSource;
        }

        public bool ValidationKey(ref string key)
        {
            Computer c = new Computer();
            key = c.CpuID + c.DiskID + c.MacAddress;
            key = key.Replace(":", "").Replace(" ", "");
            string key_md5_1 = Common.MD5ToString(key);
            string key_md5_2 = Common.MD5ToString(key + "chxhzhxm");
            string key_md5 = key_md5_1 + key_md5_2;
            DataTable dt = new Bussiness().GetKeyConfigInfo();
            string KeyEncryption = dt.Rows[0]["KeyEncryption"].ToString();

            if (key_md5 != KeyEncryption)
            {
                return false;
            }

            return true;
        }
    }
}
