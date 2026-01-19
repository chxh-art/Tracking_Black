using Chxh.Core;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace 注册机
{
    /// <summary>
    /// MainWindow.xaml 的交互逻辑
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        public string GetKeyEncryption(string key)
        {
            string key_md5_1 = Common.MD5ToString(key);
            string key_md5_2 = Common.MD5ToString(key + "genzong");
            return key_md5_1 + key_md5_2;
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (txtKey.Text.Trim() == "")
            {
                MessageBox.Show("请填写机器码");
                return;
            }

            int times = Common.ConvertToInt(txtTimes.Text.Trim());
            if (times <= 0)
            {
                MessageBox.Show("请填写次数");
                return;
            }

            //string keyEncryption = Common.GetKeyEncryption(txtKey.Text.Trim());
            string keyEncryption = Common.GetKeyEncryptionAndAes(txtKey.Text.Trim(), times);

            txtKeyEncryption.Text = keyEncryption;
        }
    }
}
