using Chxh.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Timers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace 单机版跟踪_WPF
{
    /// <summary>
    /// ResultDialog.xaml 的交互逻辑
    /// </summary>
    public partial class ResultDialog : Window
    {
        public int bootsNumber = 0;
        public int inningsNumber = 0;
        public int B6 = 0;
        public string WenJianJia = "";
        int dianShu = -1;
        string r = "";
        DispatcherTimer timer = new DispatcherTimer();

        public ResultDialog()
        {
            InitializeComponent();
            this.KeyDown += ResultDialog_KeyDown;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            timer.Stop();
            //new Bussiness().AddLog("定时器停止");

            MainWindow win = (MainWindow)this.Owner;
            win.Stop();
        }

        private void ResultDialog_KeyDown(object sender, KeyEventArgs e)
        {
            //switch (e.Key)
            //{
            //    case Key.NumPad0:
            //        dianShu = 0;
            //        break;
            //    case Key.NumPad1:
            //        dianShu = 1;
            //        break;
            //    case Key.NumPad2:
            //        dianShu = 2;
            //        break;
            //    case Key.NumPad3:
            //        dianShu = 3;
            //        break;
            //    case Key.NumPad4:
            //        dianShu = 4;
            //        break;
            //    case Key.NumPad5:
            //        dianShu = 5;
            //        break;
            //    case Key.NumPad6:
            //        dianShu = 6;
            //        break;
            //    case Key.NumPad7:
            //        dianShu = 7;
            //        break;
            //    case Key.NumPad8:
            //        dianShu = 8;
            //        break;
            //    case Key.NumPad9:
            //        dianShu = 9;
            //        break;
            //    case Key.Enter:
            //        UpdateDianShu();
            //        break;
            //    default:
            //        break;
            //}
        }

        private void UpdateDianShu()
        {
            if (B6 == 1)
            {
                return;
            }

            if (dianShu < 0)
            {
                MessageBox.Show("请先输入点数");
                return;
            }

            if (CheckResult(ResultEnum.Zhuang, r) && dianShu == 6)
            {

                string url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/b6.png";
                string bg = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/b6_bg.png";
                this.Background = new ImageBrush
                {
                    ImageSource = new BitmapImage(new Uri(bg, UriKind.Absolute)),
                    Stretch = Stretch.Uniform
                };

                lblB6.Background = new ImageBrush
                {
                    ImageSource = new BitmapImage(new Uri(url, UriKind.Absolute)),
                    Stretch = Stretch.Uniform
                };
            }

            if (new Bussiness().UpdateDianShu(bootsNumber, inningsNumber, dianShu) > 0)
            {
                MainWindow win = (MainWindow)this.Owner;
                win.SetDaLuDianShu(dianShu);
                //win.Stop();
            }
        }

        public void Init(Dictionary<int, PuKeEntity> PlayerDic, Dictionary<int, PuKeEntity> BankerDic, string Result, int DianShu, int tanChu, int type, int isDaLuShowLucky, int isResultShowLucky, int isDaLuShowLX, int isResultShowLX)
        {
            timer.Interval = new TimeSpan(0, 0, tanChu);
            timer.IsEnabled = false;
            timer.Tick += new EventHandler(Timer_Tick);
            timer.Start();


            r = Result;
            string url = "";
            string bg = "";
            if (CheckResult(ResultEnum.Zhuang, Result) == true)
            {
                if ((isDaLuShowLucky == 1 || isResultShowLucky == 1) && DianShu == 6)
                {
                    if (CheckResult(ResultEnum.ZhuangDui, Result) && CheckResult(ResultEnum.XianDui, Result))
                    {
                        url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/"+ WenJianJia + "b6_zdxd.png";
                    }
                    else if (CheckResult(ResultEnum.ZhuangDui, Result))
                    {
                        url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "b6_zd.png";
                    }
                    else if (CheckResult(ResultEnum.XianDui, Result))
                    {
                        url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "b6_xd.png";
                    }
                    else
                    {
                        url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "b6.png";
                    }

                    bg = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/b6_bg.png";
                }
                else if ((isDaLuShowLX == 1 || isResultShowLX == 1) && DianShu == 7)
                {
                    if (CheckResult(ResultEnum.ZhuangDui, Result) && CheckResult(ResultEnum.XianDui, Result))
                    {
                        url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "long7_zdxd.png";
                    }
                    else if (CheckResult(ResultEnum.ZhuangDui, Result))
                    {
                        url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "long7_zd.png";
                    }
                    else if (CheckResult(ResultEnum.XianDui, Result))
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
                    if (CheckResult(ResultEnum.ZhuangDui, Result) && CheckResult(ResultEnum.XianDui, Result))
                    {
                        url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "zhuang_zdxd.png";
                    }
                    else if (CheckResult(ResultEnum.ZhuangDui, Result))
                    {
                        url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "zhuang_zd.png";
                    }
                    else if (CheckResult(ResultEnum.XianDui, Result))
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
            else if (CheckResult(ResultEnum.Xian, Result) == true)
            {
                if ((isDaLuShowLX == 1 || isResultShowLX == 1) && DianShu == 8)
                {
                    if (CheckResult(ResultEnum.ZhuangDui, Result) && CheckResult(ResultEnum.XianDui, Result))
                    {
                        url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "xiong8_zdxd.png";
                    }
                    else if (CheckResult(ResultEnum.ZhuangDui, Result))
                    {
                        url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "xiong8_zd.png";
                    }
                    else if (CheckResult(ResultEnum.XianDui, Result))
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
                    if (CheckResult(ResultEnum.ZhuangDui, Result) && CheckResult(ResultEnum.XianDui, Result))
                    {
                        url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "xian_zdxd.png";
                    }
                    else if (CheckResult(ResultEnum.ZhuangDui, Result))
                    {
                        url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "xian_zd.png";
                    }
                    else if (CheckResult(ResultEnum.XianDui, Result))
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
                if (CheckResult(ResultEnum.ZhuangDui, Result) && CheckResult(ResultEnum.XianDui, Result))
                {
                    url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "he_zdxd.png";
                }
                else if (CheckResult(ResultEnum.ZhuangDui, Result))
                {
                    url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "he_zd.png";
                }
                else if (CheckResult(ResultEnum.XianDui, Result))
                {
                    url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "he_xd.png";
                }
                else
                {
                    url = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/" + WenJianJia + "he.png";
                }

                bg = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/he_bg.png";
            }


            this.Background = new ImageBrush
            {
                ImageSource = new BitmapImage(new Uri(bg, UriKind.Absolute)),
                Stretch = Stretch.Uniform
            };

            lblB6.Background = new ImageBrush
            {
                ImageSource = new BitmapImage(new Uri(url, UriKind.Absolute)),
                Stretch = Stretch.Uniform
            };

            if (type == 0)
            {
                lblXian.Visibility = Visibility.Hidden;
                lblzhuang.Visibility = Visibility.Hidden;
                return;
            }



            string url_z = "";
            string path = "pack://application:,,,/单机版跟踪_WPF;component/Properties/../Images/pk/";
            string r_z = "";
            string r_x = "";
            foreach (int key in BankerDic.Keys)
            {
                url_z = "pk_" + BankerDic[key].HuaSe + "_" + BankerDic[key].DianShu + ".png";
                r_z += "," + BankerDic[key].DianShu;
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
                    url_z = "pk_h_" + BankerDic[key].HuaSe + "_" + BankerDic[key].DianShu + ".png";
                    lbl_zhuang_3.Background = new ImageBrush
                    {
                        ImageSource = new BitmapImage(new Uri(path + url_z, UriKind.Absolute)),
                        Stretch = Stretch.Uniform
                    };
                }
            }


            foreach (int key in PlayerDic.Keys)
            {
                url_z = "pk_" + PlayerDic[key].HuaSe + "_" + PlayerDic[key].DianShu + ".png";
                r_x += "," + PlayerDic[key].DianShu;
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
                    url_z = "pk_h_" + PlayerDic[key].HuaSe + "_" + PlayerDic[key].DianShu + ".png";
                    lbl_xian_3.Background = new ImageBrush
                    {
                        ImageSource = new BitmapImage(new Uri(path + url_z, UriKind.Absolute)),
                        Stretch = Stretch.Uniform
                    };
                }
            }

            //new Bussiness().AddLog("庄：" + r_z + "    闲:" + r_x);
        }

        private bool CheckResult(ResultEnum res, string r)
        {
            return ("," + r + ",").IndexOf("," + ((int)res).ToString() + ",") >= 0;
        }
    }
}
