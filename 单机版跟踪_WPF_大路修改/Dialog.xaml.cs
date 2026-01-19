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
        private int OldShowDaLuLX = 0;
        private int OldShowResultLX = 0;
        private int OldShowDaLuLucky = 0;
        private int OldShowResultLucky = 0;
        private int OldLanguage = 0;
        private List<string> ComList = null;

        public Dialog()
        {
            InitializeComponent();
        }

        public void Init(int language, string min, string max, string min_t, string max_t, string min_d, string max_d, string min_l, string max_l, string min_p, string max_p, string min_x, string max_x, string tablet, string gongGao, int tanChu, string com, int rate, string backgroundColor, int isShowTime, int timeType, int isDaLuShowLX, int isResultShowLX, int isDaLuShowLucky, int isResultShowLucky, int SXLOnOff, List<string> list)
        {
            InitLanguage(language);

            txtMin.Text = min;
            txtMax.Text = max;
            txtMin_T.Text = min_t;
            txtMax_T.Text = max_t;
            txtMin_D.Text = min_d;
            txtMax_D.Text = max_d;
            txtMin_L.Text = min_l;
            txtMax_L.Text = max_l;
            txtMin_P.Text = min_p;
            txtMax_P.Text = max_p;
            txtMin_X.Text = min_x;
            txtMax_X.Text = max_x;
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

            if (language == 0)
            {
                cbLanguage.Text = "中文";
            }
            else
            {
                cbLanguage.Text = "English";
            }
            OldLanguage = language;


            txtBackground.Text = backgroundColor;
            txtColor_BJ.Background = (SolidColorBrush)(new BrushConverter().ConvertFrom(backgroundColor));
            if (isShowTime == 1)
            {
                txtIsShowTime.SelectedIndex = 0;
            }
            else
            {
                txtIsShowTime.SelectedIndex = 1;
            }

            if (SXLOnOff == 1)
            {
                txtSXLOnOff.SelectedIndex = 0;
            }
            else
            {
                txtSXLOnOff.SelectedIndex = 1;
            }

            if (timeType == 1)
            {
                txtTimeType.SelectedIndex = 0;
            }
            else
            {
                txtTimeType.SelectedIndex = 1;
            }

            //if (isDaLuShowLX == 1)
            //{
            //    cbIsShowDaLuLX.IsChecked = true;
            //}
            //else
            //{
            //    cbIsShowDaLuLX.IsChecked = false;
            //}
            OldShowDaLuLX = isDaLuShowLX;

            if (isResultShowLX == 1)
            {
                cbIsShowResultLX.IsChecked = true;
            }
            else
            {
                cbIsShowResultLX.IsChecked = false;
            }
            OldShowResultLX = isResultShowLX;

            if (isResultShowLucky == 1)
            {
                cbIsShowResultLucky.IsChecked = true;
            }
            else
            {
                cbIsShowResultLucky.IsChecked = false;
            }
            OldShowResultLucky = isResultShowLucky;

            if (isDaLuShowLucky == 1)
            {
                cbIsShowDaLuLucky.IsChecked = true;
            }
            else
            {
                cbIsShowDaLuLucky.IsChecked = false;
            }
            OldShowDaLuLucky = isDaLuShowLucky;


            if (isDaLuShowLX == 1)
            {
                cbIsShowDaLuLX.IsChecked = true;
            }
            else
            {
                cbIsShowDaLuLX.IsChecked = false;
            }
            OldShowDaLuLX = isDaLuShowLX;

            ShowOrHidePair(isResultShowLX == 1 || isDaLuShowLX == 1, isResultShowLucky == 1 || isDaLuShowLucky == 1);
        }

        private void InitLanguage(int language)
        {
            if (language == 1)
            {

                lblLanguage.Content = "Language";
                lblTablet.Content = "tablet";
                lblMin.Content = "Bets Min";
                lblMax.Content = "Bets Max";
                lblMin_T.Content = "Tie Min";
                lblMax_T.Content = "Tie Max";
                lblMin_P.Content = "Pair Min";
                lblMax_P.Content = "Pair Max";
                lblMin_D.Content = "Lucky 6 Min";
                lblMax_D.Content = "Lucky 6 Max";
                lblMin_L.Content = "Dragon 7 Min";
                lblMax_L.Content = "Dragon 7 Max";
                lblMin_X.Content = "Panda 8 Min";
                lblMax_X.Content = "Panda 8 Max";
                lblTanChu.Content = "Results Duration";
                lblCom.Content = "Serial Port";
                lblRate.Content = "Rate";

                lblSxlOnOff.Content = "3-Star";
                cbiSXLOn.Content = "on";
                cbiSXLOff.Content = "off";

                lblIsShowTime.Content = "O'clock";
                cbiShowTimeOn.Content = "on";
                cbiShowTimeOff.Content = "off";

                lblTimeType.Content = "Time";
                cbiTimeType24.Content = "24 hours";
                cbiTimeType12.Content = "12 hours";

                lblBackground.Content = "Background color";
                lblGongGao.Content = "Tips";

                lblIsShowResultLucky.Content = "Display Lucky6 in BeadRoad";
                lblIsShowResultLX.Content = "Display Dragon7/Panda8 in BeadRoad";
                lblIsShowDaLuLucky.Content = "Display Lucky6 in BigRoad";
                lblIsShowDaLuLX.Content = "Display Dragon7/Bear8 in BigRoad";
                cbIsShowResultLucky.Content = "yes";
                cbIsShowResultLX.Content = "yes";
                cbIsShowDaLuLucky.Content = "yes";
                cbIsShowDaLuLX.Content = "yes";

                btnSave.Content = "Confirm";
                btnLoadHistory.Content = "Load";
                btnCancel.Content = "Cancel";
                btnModifyLogo.Content = "Change Logo";
                btnShoeReset.Content = "Shoe Reset";
            }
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
                //this.Owner.Hide();

                MainWindowViewer win = new 单机版跟踪_WPF.MainWindowViewer();
                win.InitJson(dt);
                win.Owner = this.Owner;
                this.Close();
                win.ShowDialog();
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {

            if (cbLanguage.Text == "")
            {
                if (OldLanguage == 1)
                {
                    MessageBox.Show("Please select language!");
                }
                else
                {
                    MessageBox.Show("请选择语言!");
                }
                return;
            }

            if (txtMin.Text.Trim() == "")
            {
                if (OldLanguage == 1)
                {
                    MessageBox.Show("Please input Bets Min!");
                }
                else
                {
                    MessageBox.Show("请输入最小投注!");
                }
                return;
            }

            if (txtMax.Text.Trim() == "")
            {
                if (OldLanguage == 1)
                {
                    MessageBox.Show("Please input Bets Max!");
                }
                else
                {
                    MessageBox.Show("请输入最大投注!");
                }
                return;
            }




            if (txtMin_T.Text.Trim() == "")
            {
                if (OldLanguage == 1)
                {
                    MessageBox.Show("Please input Tie Min!");
                }
                else
                {
                    MessageBox.Show("请输入和最小投注!");
                }
                return;
            }

            if (txtMax_T.Text.Trim() == "")
            {
                if (OldLanguage == 1)
                {
                    MessageBox.Show("Please input Tie Max!");
                }
                else
                {
                    MessageBox.Show("请输入和最大投注!");
                }
                return;
            }

            if (txtMin_P.Text.Trim() == "")
            {
                if (OldLanguage == 1)
                {
                    MessageBox.Show("Please input Pair Min!");
                }
                else
                {
                    MessageBox.Show("请输入对最小投注!");
                }
                return;
            }

            if (txtMax_P.Text.Trim() == "")
            {
                if (OldLanguage == 1)
                {
                    MessageBox.Show("Please input Pair Max!");
                }
                else
                {
                    MessageBox.Show("请输入对最大投注!");
                }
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
                if (OldLanguage == 1)
                {
                    MessageBox.Show("Please input tablet!");
                }
                else
                {
                    MessageBox.Show("请输入台桌号!");
                }
                return;
            }

            //if (txtGongGao.Text.Trim() == "")
            //{
            //    MessageBox.Show("请输入Notice!");
            //    return;
            //}

            if (txtTanChu.Text == "")
            {
                if (OldLanguage == 1)
                {
                    MessageBox.Show("Please input Results Duration!");
                }
                else
                {
                    MessageBox.Show("请输入结果弹出框持续时间!");
                }
                return;
            }

            //if (ComList != null && ComList.Count > 0)
            //{
            //    if (txtCom.Text == "")
            //    {
            //        MessageBox.Show("请选择COM口");
            //        return;
            //    }

            //    if (txtRate.Text == "")
            //    {
            //        MessageBox.Show("请输入波特率");
            //        return;
            //    }
            //}

            if (txtBackground.Text == "")
            {
                if (OldLanguage == 1)
                {
                    MessageBox.Show("Please input Background color!");
                }
                else
                {
                    MessageBox.Show("请输入背景色!");
                }
                return;
            }

            if (txtIsShowTime.Text == "")
            {
                if (OldLanguage == 1)
                {
                    MessageBox.Show("Please select O'clock!");
                }
                else
                {
                    MessageBox.Show("请选择时间开关!");
                }
                return;
            }

            int isShowTime = 0;
            if (txtIsShowTime.SelectedIndex == 0)
            {
                isShowTime = 1;
            }

            if (txtSXLOnOff.Text == "")
            {
                if (OldLanguage == 1)
                {
                    MessageBox.Show("Please select 3-Star!");
                }
                else
                {
                    MessageBox.Show("请选择三星路开关!");
                }
                return;
            }

            int SXLOnOff = 0;
            if (txtSXLOnOff.SelectedIndex == 0)
            {
                SXLOnOff = 1;
            }

            if (txtTimeType.Text == "")
            {
                if (OldLanguage == 1)
                {
                    MessageBox.Show("Please select Time!");
                }
                else
                {
                    MessageBox.Show("请选择时间制式!");
                }
                return;
            }

            int timeType = 1;
            if (txtTimeType.SelectedIndex == 1)
            {
                timeType = 2;
            }

            int isShowDaLuLX = 0;
            if (cbIsShowDaLuLX.IsChecked == true)
            {
                isShowDaLuLX = 1;
            }

            int isShowResultLX = 0;
            if (cbIsShowResultLX.IsChecked == true)
            {
                isShowResultLX = 1;
            }

            int isShowDaLuLucky = 0;
            if (cbIsShowDaLuLucky.IsChecked == true)
            {
                isShowDaLuLucky = 1;
            }

            int isShowResultLucky = 0;
            if (cbIsShowResultLucky.IsChecked == true)
            {
                isShowResultLucky = 1;
            }

            if (isShowDaLuLucky == 1 || isShowResultLucky == 1)
            {
                if (txtMin_D.Text.Trim() == "")
                {
                    MessageBox.Show("请输入" + lblMin_D.Content);
                    return;
                }

                if (txtMax_T.Text.Trim() == "")
                {
                    MessageBox.Show("请输入" + lblMax_D.Content);
                    return;
                }
            }

            if (isShowResultLX == 1 || isShowDaLuLX == 1)
            {
                if (txtMin_L.Text.Trim() == "")
                {
                    MessageBox.Show("请输入" + lblMin_L.Content);
                    return;
                }

                if (txtMax_L.Text.Trim() == "")
                {
                    MessageBox.Show("请输入" + lblMax_L.Content);
                    return;
                }

                if (txtMin_X.Text.Trim() == "")
                {
                    MessageBox.Show("请输入" + lblMin_X.Content);
                    return;
                }

                if (txtMax_X.Text.Trim() == "")
                {
                    MessageBox.Show("请输入" + lblMax_X.Content);
                    return;
                }
            }

            int language = 0;
            if (cbLanguage.Text == "English")
            {
                language = 1;
            }

            string gongGao = txtGongGao.Text.Trim();

            if (new Bussiness().UpdateConfig(language, txtMin.Text.Trim(), txtMax.Text.Trim(), txtMin_T.Text.Trim(), txtMax_T.Text.Trim(), txtMin_D.Text.Trim(), txtMax_D.Text.Trim(), txtMin_L.Text.Trim(), txtMax_L.Text.Trim(), txtMin_P.Text.Trim(), txtMax_P.Text.Trim(), txtMin_X.Text.Trim(), txtMax_X.Text.Trim(), txtTablet.Text.Trim(), gongGao, txtCom.Text, txtRate.Text, txtTanChu.Text, isShowTime, timeType, txtBackground.Text, isShowDaLuLX, isShowResultLX, isShowDaLuLucky, isShowResultLucky, SXLOnOff) > 0)
            {
                MainWindow win = (MainWindow)this.Owner;
                win.tablet = txtTablet.Text.Trim();
                win.minBet = txtMin.Text.Trim();
                win.maxBet = txtMax.Text.Trim();
                win.minBet_T = txtMin_T.Text.Trim();
                win.maxBet_T = txtMax_T.Text.Trim();
                win.minBet_D = txtMin_D.Text.Trim();
                win.maxBet_D = txtMax_D.Text.Trim();
                win.minBet_L = txtMin_L.Text.Trim();
                win.maxBet_L = txtMax_L.Text.Trim();
                win.minBet_P = txtMin_P.Text.Trim();
                win.maxBet_P = txtMax_P.Text.Trim();
                win.minBet_X = txtMin_X.Text.Trim();
                win.maxBet_X = txtMax_X.Text.Trim();
                win.gongGao = gongGao;
                win.IsShowTime = isShowTime;
                win.timeType = timeType;
                win.backgroundColor = txtBackground.Text;
                win.isDaLuShowLX = isShowDaLuLX;
                win.isResultShowLX = isShowResultLX;
                win.isDaLuShowLucky = isShowDaLuLucky;
                win.isResultShowLucky = isShowResultLucky;
                win.tanChu = Common.ConvertToInt(txtTanChu.Text);
                win.language = language;
                win.SXLOnOff = SXLOnOff;
                win.SetConfig(1);

                //if (OldCom != txtCom.Text || OldRate != txtRate.Text)
                //{
                //    win.com = txtCom.Text;
                //    win.rate = Common.ConvertToInt(txtRate.Text);
                //    win.OpenSerialPort();
                //}

                if (isShowDaLuLX != OldShowDaLuLX || isShowResultLX != OldShowResultLX || isShowDaLuLucky != OldShowDaLuLucky || isShowResultLucky != OldShowResultLucky || language != OldLanguage)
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

        private void cbIsShowDaLuLX_Click(object sender, RoutedEventArgs e)
        {
            CheckBox cb = (CheckBox)sender;

            ShowOrHidePair(cb.IsChecked == true || cbIsShowResultLX.IsChecked == true, cbIsShowResultLucky.IsChecked == true || cbIsShowDaLuLucky.IsChecked == true);
        }

        private void cbIsShowResultLX_Click(object sender, RoutedEventArgs e)
        {
            CheckBox cb = (CheckBox)sender;

            ShowOrHidePair(cb.IsChecked == true || cbIsShowDaLuLX.IsChecked == true, cbIsShowResultLucky.IsChecked == true || cbIsShowDaLuLucky.IsChecked == true);
        }

        private void ShowOrHidePair(bool isShowLX, bool isShowLucky)
        {
            if (isShowLucky == true)
            {
                wpLuckyMin.Visibility = Visibility.Visible;
                wpLuckyMin.Margin = new Thickness(0, 5, 0, 0);
                wpLuckyMin.Height = 25;

                wpLuckyMax.Visibility = Visibility.Visible;
                wpLuckyMax.Margin = new Thickness(0, 5, 0, 0);
                wpLuckyMax.Height = 25;
            }
            else
            {
                wpLuckyMin.Visibility = Visibility.Hidden;
                wpLuckyMin.Margin = new Thickness(0);
                wpLuckyMin.Height = 0;

                wpLuckyMax.Visibility = Visibility.Hidden;
                wpLuckyMax.Margin = new Thickness(0);
                wpLuckyMax.Height = 0;
            }

            if (isShowLX == true)
            {
                wpDragonMin.Visibility = Visibility.Visible;
                wpDragonMin.Margin = new Thickness(0, 5, 0, 0);
                wpDragonMin.Height = 25;

                wpDragonMax.Visibility = Visibility.Visible;
                wpDragonMax.Margin = new Thickness(0, 5, 0, 0);
                wpDragonMax.Height = 25;


                wpPandaMin.Visibility = Visibility.Visible;
                wpPandaMin.Margin = new Thickness(0, 5, 0, 0);
                wpPandaMin.Height = 25;

                wpPandaMax.Visibility = Visibility.Visible;
                wpPandaMax.Margin = new Thickness(0, 5, 0, 0);
                wpPandaMax.Height = 25;
            }
            else
            {
                wpDragonMin.Visibility = Visibility.Hidden;
                wpDragonMin.Margin = new Thickness(0);
                wpDragonMin.Height = 0;

                wpDragonMax.Visibility = Visibility.Hidden;
                wpDragonMax.Margin = new Thickness(0);
                wpDragonMax.Height = 0;

                wpPandaMin.Visibility = Visibility.Hidden;
                wpPandaMin.Margin = new Thickness(0);
                wpPandaMin.Height = 0;

                wpPandaMax.Visibility = Visibility.Hidden;
                wpPandaMax.Margin = new Thickness(0);
                wpPandaMax.Height = 0;
            }
        }

        private void cbIsShowResultLucky_Click(object sender, RoutedEventArgs e)
        {
            CheckBox cb = (CheckBox)sender;

            ShowOrHidePair(cbIsShowResultLX.IsChecked == true || cbIsShowDaLuLX.IsChecked == true, cb.IsChecked == true || cbIsShowDaLuLucky.IsChecked == true);
        }

        private void cbIsShowDaLuLucky_Click(object sender, RoutedEventArgs e)
        {
            CheckBox cb = (CheckBox)sender;

            ShowOrHidePair(cbIsShowResultLX.IsChecked == true || cbIsShowDaLuLX.IsChecked == true, cbIsShowResultLucky.IsChecked == true || cb.IsChecked == true);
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
