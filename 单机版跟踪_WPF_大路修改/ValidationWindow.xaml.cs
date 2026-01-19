using Chxh.Core;
using System;
using System.Collections.Generic;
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
    /// ValidationWindow.xaml 的交互逻辑
    /// </summary>
    public partial class ValidationWindow : Window
    {
        public string Key = "";
        public int Times = 0;
        public ValidationWindow()
        {
            InitializeComponent();
        }

        public void init()
        {
            txtKey.Text = Key;
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (txtKeyEncryption.Text.Trim() == "")
                {
                    MessageBox.Show("请填写密钥");
                    return;
                }

                string key = "";
                string keyEncryption = txtKeyEncryption.Text.Trim();
                if (Common.ValidationKey(ref key, keyEncryption, Times) <= 0)
                {
                    MessageBox.Show("密钥错误");
                    return;
                }
                else
                {
                    using (Bussiness b = new Bussiness())
                    {
                        if (b.UpdateKeyConfig(txtKeyEncryption.Text.Trim()) > 0)
                        {
                            MainWindow win = new MainWindow();
                            win.IsValidation = false;
                            win.Show();
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("保存失败");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
    }
}
