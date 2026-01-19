using Chxh.Core;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace 单机版跟踪_WPF
{
    /// <summary>
    /// Dialog.xaml 的交互逻辑
    /// </summary>
    public partial class Dialog : Window
    {
        private string OldCom = "";
        private string OldRate = "";
        private int OldShowDaLuPair = 0;
        private int OldShowResultPair = 0;
        private List<string> ComList = null;

        public Dialog()
        {
            InitializeComponent();
        }

        public void Init(string min, string max, string min_t, string max_t, string min_d, string max_d, string tablet, string gongGao, int tanChu, string com, int rate, string backgroundColor, int isShowTime, int timeType, int isDaLuShowPair, int isResultShowPair, List<string> list)
        {
            txtMin.Text = min;
            txtMax.Text = max;
            txtMin_T.Text = min_t;
            txtMax_T.Text = max_t;
            txtMin_D.Text = min_d;
            txtMax_D.Text = max_d;
            txtTablet.Text = tablet;
            txtTanChu.Text = tanChu.ToString();
            txtGongGao.Text = gongGao.Trim();

            ComList = list;
            txtCom.ItemsSource = list;
            OldCom = com;
            if (list.Contains(com) == true)
            {
                int index = list.IndexOf(com);
                txtCom.SelectedIndex = index;
            }
            OldRate = rate.ToString();
            txtRate.Text = rate.ToString();




            txtBackground.Text = backgroundColor;
            txtColor_BJ.Background = (SolidColorBrush)(new BrushConverter().ConvertFrom(backgroundColor));
            if (isShowTime == 1)
            {
                txtIsShowTime.Text = "开";
            }
            else
            {
                txtIsShowTime.Text = "关";
            }

            if (timeType == 1)
            {
                txtTimeType.Text = "24小时";
            }
            else
            {
                txtTimeType.Text = "12小时";
            }

            if (isDaLuShowPair == 1)
            {
                cbIsShowDaLuPair.IsChecked = true;
            }
            else
            {
                cbIsShowDaLuPair.IsChecked = false;
            }
            OldShowDaLuPair = isDaLuShowPair;

            if (isResultShowPair == 1)
            {
                cbIsShowResultPair.IsChecked = true;
            }
            else
            {
                cbIsShowResultPair.IsChecked = false;
            }
            OldShowResultPair = isResultShowPair;

            ShowOrHidePair(isResultShowPair == 1 || isDaLuShowPair == 1);
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void btnLoadHistory_Click(object sender, RoutedEventArgs e)
        {
            System.Windows.Forms.OpenFileDialog dialog = new System.Windows.Forms.OpenFileDialog();
            dialog.Multiselect = false;
            dialog.Filter = "文本文档|*.txt";
            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                string fileName = dialog.FileName;
                DataTable dt = JsonHelper.ToDataTable(fileName);

                MainWindowViewer win = new 单机版跟踪_WPF.MainWindowViewer();
                win.init(dt);
                win.Owner = this.Owner;
                this.Close();
                win.ShowDialog();
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (txtMin.Text.Trim() == "")
            {
                MessageBox.Show("请输入庄闲Min!");
                return;
            }

            if (txtMax.Text.Trim() == "")
            {
                MessageBox.Show("请输入庄闲Max!");
                return;
            }


            //if (txtMin_D.Text.Trim() == "")
            //{
            //    MessageBox.Show("请输入对子Min!");
            //    return;
            //}

            //if (txtMax_D.Text.Trim() == "")
            //{
            //    MessageBox.Show("请输入对子Max!");
            //    return;
            //}

            if (txtTablet.Text.Trim() == "")
            {
                MessageBox.Show("请输入Tablet!");
                return;
            }

            //if (txtGongGao.Text.Trim() == "")
            //{
            //    MessageBox.Show("请输入Notice!");
            //    return;
            //}

            if (txtTanChu.Text == "")
            {
                MessageBox.Show("请输入结果弹出框持续时间");
                return;
            }

            if (ComList != null && ComList.Count > 0)
            {
                if (txtCom.Text == "")
                {
                    MessageBox.Show("请选择COM口");
                    return;
                }

                if (txtRate.Text == "")
                {
                    MessageBox.Show("请输入波特率");
                    return;
                }
            }

            if (txtBackground.Text == "")
            {
                MessageBox.Show("请输入背景色");
                return;
            }

            if (txtIsShowTime.Text == "")
            {
                MessageBox.Show("请选择时间开关");
                return;
            }

            int isShowTime = 0;
            if (txtIsShowTime.Text == "开")
            {
                isShowTime = 1;
            }

            if (txtTimeType.Text == "")
            {
                MessageBox.Show("请选择时间制式");
                return;
            }

            if (txtMin_T.Text.Trim() == "")
            {
                MessageBox.Show("请输入和最小投注");
                return;
            }

            if (txtMax_T.Text.Trim() == "")
            {
                MessageBox.Show("请输入和最大投注");
                return;
            }

            int timeType = 1;
            if (txtTimeType.Text == "12小时")
            {
                timeType = 2;
            }

            int isShowDaLuPair = 0;
            if (cbIsShowDaLuPair.IsChecked == true)
            {
                isShowDaLuPair = 1;
            }

            int isShowResultPair = 0;
            if (cbIsShowResultPair.IsChecked == true)
            {
                isShowResultPair = 1;
            }

            if (isShowResultPair == 1 || isShowDaLuPair == 1)
            {
                if (txtMin_D.Text.Trim() == "")
                {
                    MessageBox.Show("请输入对最小投注");
                    return;
                }

                if (txtMax_D.Text.Trim() == "")
                {
                    MessageBox.Show("请输入对最大投注");
                    return;
                }
            }


            string gongGao = txtGongGao.Text.Trim();

            if (new Bussiness().UpdateConfig(txtMin.Text.Trim(), txtMax.Text.Trim(), txtMin_T.Text.Trim(), txtMax_T.Text.Trim(), txtMin_D.Text.Trim(), txtMax_D.Text.Trim(), txtTablet.Text.Trim(), gongGao, txtCom.Text, txtRate.Text, txtTanChu.Text, isShowTime, timeType, txtBackground.Text, isShowDaLuPair, isShowResultPair) > 0)
            {
                MainWindow win = (MainWindow)this.Owner;
                win.tablet = txtTablet.Text.Trim();
                win.minBet = txtMin.Text.Trim();
                win.maxBet = txtMax.Text.Trim();
                win.minBet_T = txtMin_T.Text.Trim();
                win.maxBet_T = txtMax_T.Text.Trim();
                win.minBet_D = txtMin_D.Text.Trim();
                win.maxBet_D = txtMax_D.Text.Trim();
                win.gongGao = gongGao;
                win.tanChu = Common.ConvertToInt(txtTanChu.Text);
                win.IsShowTime = isShowTime;
                win.timeType = timeType;
                win.backgroundColor = txtBackground.Text;
                win.isDaLuShowPair = isShowDaLuPair;
                win.isResultShowPair = isShowResultPair;
                win.SetConfig(1);

                if (OldCom != txtCom.Text || OldRate != txtRate.Text)
                {
                    win.com = txtCom.Text;
                    win.rate = Common.ConvertToInt(txtRate.Text);
                    win.OpenSerialPort();
                }

                if (isShowDaLuPair != OldShowDaLuPair || isShowResultPair != OldShowResultPair)
                {
                    win.ClearData();
                    win.init();
                }
                MessageBox.Show("保存成功");

                this.Close();
            }
            else
            {
                MessageBox.Show("保存失败");
            }
        }

        private void btnModifyLogo_Click(object sender, RoutedEventArgs e)
        {
            System.Windows.Forms.OpenFileDialog dialog = new System.Windows.Forms.OpenFileDialog();
            dialog.Multiselect = false;
            dialog.Filter = "png图片|*.png";
            MainWindow win = (MainWindow)this.Owner;
            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                string filename = dialog.FileName;
                //将文件流写入文件
                string savePath = "logo/" + DateTime.Now.ToString("yyyyMMddHHmmssfff") + ".png";
                new Bussiness().UpdateLogo(savePath);
                win.SetLogo(filename);

                using (FileStream write = new FileStream(savePath, FileMode.OpenOrCreate, FileAccess.ReadWrite, System.IO.FileShare.Read))
                {
                    byte[] img = File.ReadAllBytes(filename);

                    write.Write(img, 0, img.Count());
                    write.Close();

                    MessageBox.Show("Change Successful");
                }
            }
        }

        private void btnShoeReset_Click(object sender, RoutedEventArgs e)
        {
            MainWindow win = (MainWindow)this.Owner;
            win.newBoot();
            new Bussiness().UpdateConfig(0, 1);
            win.SetBootsNumber(0);
        }

        private void btnSaveCom_Click(object sender, RoutedEventArgs e)
        {
            if (txtCom.Text == "")
            {
                MessageBox.Show("请选择COM口");
                return;
            }

            if (txtRate.Text == "")
            {
                MessageBox.Show("请输入波特率");
                return;
            }

            if (new Bussiness().UpdateConfig(txtCom.Text.Trim(), txtRate.Text.Trim()) > 0)
            {
                MainWindow win = (MainWindow)this.Owner;
                win.com = txtCom.Text;
                win.rate = Common.ConvertToInt(txtRate.Text);
                win.OpenSerialPort();


                MessageBox.Show("Save Successful");
                this.Close();
            }
            else
            {
                MessageBox.Show("Save Error");
            }
        }

        private void txtColor_BJ_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            System.Windows.Forms.ColorDialog colorDialog = new System.Windows.Forms.ColorDialog();
            if (colorDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                System.Drawing.SolidBrush sb = new System.Drawing.SolidBrush(colorDialog.Color);
                SolidColorBrush solidColorBrush = new SolidColorBrush(System.Windows.Media.Color.FromArgb(sb.Color.A, sb.Color.R, sb.Color.G, sb.Color.B));
                string color = System.Drawing.ColorTranslator.ToHtml(System.Drawing.Color.FromArgb(colorDialog.Color.R, colorDialog.Color.G, colorDialog.Color.B));
                txtColor_BJ.Background = solidColorBrush;
                txtBackground.Text = color.ToUpper();
            }
        }

        private void cbIsShowDaLuPair_Click(object sender, RoutedEventArgs e)
        {
            CheckBox cb = (CheckBox)sender;

            ShowOrHidePair(cb.IsChecked == true || cbIsShowResultPair.IsChecked == true);
        }

        private void cbIsShowResultPair_Click(object sender, RoutedEventArgs e)
        {
            CheckBox cb = (CheckBox)sender;

            ShowOrHidePair(cb.IsChecked == true || cbIsShowDaLuPair.IsChecked == true);
        }

        private void ShowOrHidePair(bool isShow)
        {
            if (isShow == true)
            {
                wpPairMin.Visibility = Visibility.Visible;
                wpPairMin.Margin = new Thickness(0, 5, 0, 0);
                wpPairMin.Height = 25;

                wpPairMax.Visibility = Visibility.Visible;
                wpPairMax.Margin = new Thickness(0, 5, 0, 0);
                wpPairMax.Height = 25;
            }
            else
            {
                wpPairMin.Visibility = Visibility.Hidden;
                wpPairMin.Margin = new Thickness(0);
                wpPairMin.Height = 0;

                wpPairMax.Visibility = Visibility.Hidden;
                wpPairMax.Margin = new Thickness(0);
                wpPairMax.Height = 0;
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void txt_LostFocus(object sender, RoutedEventArgs e)
        {
            TextBox txt = (TextBox)sender;
            int bet = Common.ConvertToInt(txt.Text.Trim().Replace(",", ""));
            if (bet > 0)
            {
                txt.Text = bet.ToString("#,###");
            }
            else
            {
                txt.Text = "";
            }
        }
    }
}
