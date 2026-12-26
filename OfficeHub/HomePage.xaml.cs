using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.System;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;

// https://go.microsoft.com/fwlink/?LinkId=234238 上介绍了“空白页”项模板

namespace OfficeHub
{
    /// <summary>
    /// 可用于自身或导航至 Frame 内部的空白页。
    /// </summary>
    public sealed partial class HomePage : Page
    {
        private TimeSpan now = DateTime.Now.TimeOfDay;
        private TimeSpan morning = new TimeSpan(12, 0, 0);
        private TimeSpan noon = new TimeSpan(14, 0, 0);
        private TimeSpan aftnoon = new TimeSpan(16, 0, 0);
        private TimeSpan night = new TimeSpan(24, 0, 0);

        public HomePage()
        {
            this.InitializeComponent();

            this.Loaded += updateGreet;

            DldOffice.Click += ToDldMSOffice;
            DldOfficeTP.Click += ToDldOfficeTP;
            BuyOffice.Click += ToBuyOffice;
        }

        private void updateGreet(object sender, RoutedEventArgs e)
        {
            if (now < morning)
            {
                GreetTitle.Text = "早上好";
            }
            else if (now < noon)
            {
                GreetTitle.Text = "中午好";
            }
            else if (now < aftnoon)
            {
                GreetTitle.Text = "下午好";
            }
            else if (now < night)
            {
                GreetTitle.Text = "晚上好";
            }
        }

        private async void ToBuyOffice(object sender, RoutedEventArgs args)
        {
            await Launcher.LaunchUriAsync(new Uri("https://www.microsoft.com/zh-cn/microsoft-365/buy/compare-all-microsoft-365-products?icid=mscom_marcom_M365#FamilyAnnualPaidYearly"));
        }

        private async void ToDldMSOffice(object sender, RoutedEventArgs args)
        {
            await Launcher.LaunchUriAsync(new Uri("https://www.microsoft.com/zh-cn/download/office"));
        }

        private async void ToDldOfficeTP(object sender, RoutedEventArgs args)
        {
            await Launcher.LaunchUriAsync(new Uri("https://www.officetool.plus/zh-cn/"));
        }
    }
}
