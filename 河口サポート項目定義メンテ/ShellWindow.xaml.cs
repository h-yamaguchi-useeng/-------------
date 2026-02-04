using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using 河口サポート項目定義メンテ.Pages;

namespace 河口サポート項目定義メンテ
{
    public partial class ShellWindow : Window
    {
        private KoumokuMainPage? _koumokuPage;
        private MessageMainPage? _messagePage;

        public ShellWindow()
        {
            InitializeComponent();

            Loaded += ShellWindow_Loaded;
        }

        private void ShellWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // 初期画面として項目定義メンテを表示
            NavigateTo("Koumoku");
        }

        private void BtnHamburger_Click(object sender, RoutedEventArgs e)
        {
            ToggleDrawer();
        }

        private void ToggleDrawer()
        {
            if (drawerPanel.Visibility == Visibility.Collapsed)
            {
                drawerPanel.Visibility = Visibility.Visible;
                overlay.Visibility = Visibility.Visible;
            }
            else
            {
                drawerPanel.Visibility = Visibility.Collapsed;
                overlay.Visibility = Visibility.Collapsed;
            }
        }

        private void Overlay_Click(object sender, MouseButtonEventArgs e)
        {
            CloseDrawer();
        }

        private void CloseDrawer()
        {
            drawerPanel.Visibility = Visibility.Collapsed;
            overlay.Visibility = Visibility.Collapsed;
        }

        private void MenuItem_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is TreeViewItem item && item.Tag is string pageKey)
            {
                NavigateTo(pageKey);
                CloseDrawer();
            }
        }

        private void NavigateTo(string pageKey)
        {
            switch (pageKey)
            {
                case "Koumoku":
                    _koumokuPage ??= new KoumokuMainPage();
                    contentFrame.Content = _koumokuPage;
                    txtPageTitle.Text = "マスタメンテナンス - 項目定義メンテ";
                    break;

                case "Message":
                    _messagePage ??= new MessageMainPage();
                    contentFrame.Content = _messagePage;
                    txtPageTitle.Text = "マスタメンテナンス - メッセージメンテ";
                    break;
            }
        }
    }
}
