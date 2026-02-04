using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using 河口サポート項目定義メンテ.Models.Entities;
using 河口サポート項目定義メンテ.ViewModels;

namespace 河口サポート項目定義メンテ.Pages
{
    public partial class MessageMainPage : Page
    {
        private readonly MessageMainViewModel _viewModel;

        public MessageMainPage()
        {
            InitializeComponent();

            _viewModel = new MessageMainViewModel();
            DataContext = _viewModel;

            _viewModel.OnNewRequested += OpenNewDialog;
            _viewModel.OnEditRequested += OpenEditDialog;

            Loaded += MessageMainPage_Loaded;
        }

        private async void MessageMainPage_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                await _viewModel.SearchAsync();
                dgMessages.ItemsSource = _viewModel.Messages;
                txtRecordCount.Text = _viewModel.RecordCountText.Value;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"データの読み込みに失敗しました。\n{ex.Message}",
                    "エラー", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _viewModel.SearchMessageKb.Value = txtMessageKb.Text;
                _viewModel.SearchMessage.Value = txtMessage.Text;
                await _viewModel.SearchAsync();
                dgMessages.ItemsSource = _viewModel.Messages;
                txtRecordCount.Text = _viewModel.RecordCountText.Value;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"検索に失敗しました。\n{ex.Message}",
                    "エラー", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnNew_Click(object sender, RoutedEventArgs e)
        {
            OpenNewDialog();
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            var selectedItem = dgMessages.SelectedItem as MessageEntity;
            if (selectedItem != null)
            {
                OpenEditDialog(selectedItem);
            }
            else
            {
                MessageBox.Show("編集する項目を選択してください。", "確認", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private async void OpenNewDialog()
        {
            var detailWindow = new MessageDetailWindow();
            detailWindow.Owner = Window.GetWindow(this);
            detailWindow.InitializeForNew();

            if (detailWindow.ShowDialog() == true)
            {
                await _viewModel.SearchAsync();
                dgMessages.ItemsSource = _viewModel.Messages;
                txtRecordCount.Text = _viewModel.RecordCountText.Value;
            }
        }

        private async void OpenEditDialog(MessageEntity entity)
        {
            var detailWindow = new MessageDetailWindow();
            detailWindow.Owner = Window.GetWindow(this);
            await detailWindow.InitializeForEditAsync(entity.MessageKb);

            if (detailWindow.ShowDialog() == true)
            {
                await _viewModel.SearchAsync();
                dgMessages.ItemsSource = _viewModel.Messages;
                txtRecordCount.Text = _viewModel.RecordCountText.Value;
            }
        }

        private void DataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var selectedItem = dgMessages.SelectedItem as MessageEntity;
            if (selectedItem != null)
            {
                OpenEditDialog(selectedItem);
            }
        }

        private async void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var selectedItem = dgMessages.SelectedItem as MessageEntity;
            if (selectedItem == null)
            {
                MessageBox.Show("削除する項目を選択してください。", "確認", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var result = MessageBox.Show(
                $"メッセージ「{selectedItem.MessageKb}」を削除しますか？",
                "削除確認", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    _viewModel.SelectedItem.Value = selectedItem;
                    await _viewModel.DeleteAsync();
                    dgMessages.ItemsSource = _viewModel.Messages;
                    txtRecordCount.Text = _viewModel.RecordCountText.Value;
                    MessageBox.Show("削除しました。", "完了", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"削除に失敗しました。\n{ex.Message}",
                        "エラー", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}
