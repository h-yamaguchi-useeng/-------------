using System.Windows;
using 河口サポート項目定義メンテ.ViewModels;

namespace 河口サポート項目定義メンテ
{
    public partial class MessageDetailWindow : Window
    {
        private readonly MessageDetailViewModel _viewModel;

        public MessageDetailWindow()
        {
            InitializeComponent();

            _viewModel = new MessageDetailViewModel();
            DataContext = _viewModel;

            _viewModel.OnCloseRequested += OnCloseRequested;
        }

        public void InitializeForNew()
        {
            _viewModel.InitializeForNew();
            txtMessageKb.IsEnabled = true;
        }

        public async Task InitializeForEditAsync(string messageKb)
        {
            await _viewModel.InitializeForEditAsync(messageKb);
            txtMessageKb.IsEnabled = false;  // 編集時は主キーを変更不可
        }

        private void OnCloseRequested(bool result)
        {
            DialogResult = result;
            Close();
        }

        private async void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            var validationError = _viewModel.Validate();
            if (validationError != null)
            {
                MessageBox.Show(validationError, "入力エラー", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                await _viewModel.SaveAsync();
                MessageBox.Show("保存しました。", "完了", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存に失敗しました。\n{ex.Message}",
                    "エラー", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        protected override void OnClosed(EventArgs e)
        {
            _viewModel.Dispose();
            base.OnClosed(e);
        }
    }
}
