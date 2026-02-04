using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using 河口サポート項目定義メンテ.Models.Entities;
using 河口サポート項目定義メンテ.ViewModels;

namespace 河口サポート項目定義メンテ
{
    public partial class MainWindow : Window
    {
        private readonly MainViewModel _viewModel;

        public MainWindow()
        {
            InitializeComponent();

            _viewModel = new MainViewModel();
            DataContext = _viewModel;

            _viewModel.OnNewRequested += OpenNewDialog;
            _viewModel.OnEditRequested += OpenEditDialog;

            Loaded += MainWindow_Loaded;
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                await _viewModel.SearchAsync();
                dgFieldSettings.ItemsSource = _viewModel.FieldSettings;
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
                _viewModel.SearchProgramId.Value = txtProgramId.Text;
                _viewModel.SearchFieldName.Value = txtFieldName.Text;
                _viewModel.SearchLabel.Value = txtLabel.Text;
                await _viewModel.SearchAsync();
                dgFieldSettings.ItemsSource = _viewModel.FieldSettings;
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
            var selectedItem = dgFieldSettings.SelectedItem as FieldSettingEntity;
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
            var detailWindow = new DetailWindow();
            detailWindow.Owner = this;
            detailWindow.InitializeForNew();

            if (detailWindow.ShowDialog() == true)
            {
                await _viewModel.SearchAsync();
                dgFieldSettings.ItemsSource = _viewModel.FieldSettings;
                txtRecordCount.Text = _viewModel.RecordCountText.Value;
            }
        }

        private async void OpenEditDialog(FieldSettingEntity entity)
        {
            var detailWindow = new DetailWindow();
            detailWindow.Owner = this;
            await detailWindow.InitializeForEditAsync(entity.FieldName);

            if (detailWindow.ShowDialog() == true)
            {
                await _viewModel.SearchAsync();
                dgFieldSettings.ItemsSource = _viewModel.FieldSettings;
                txtRecordCount.Text = _viewModel.RecordCountText.Value;
            }
        }

        private void DataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var selectedItem = dgFieldSettings.SelectedItem as FieldSettingEntity;
            if (selectedItem != null)
            {
                OpenEditDialog(selectedItem);
            }
        }

        private async void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var selectedItem = dgFieldSettings.SelectedItem as FieldSettingEntity;
            if (selectedItem == null)
            {
                MessageBox.Show("削除する項目を選択してください。", "確認", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var result = MessageBox.Show(
                $"項目「{selectedItem.FieldName}」を削除しますか？\n関連する入力チェック定義もすべて削除されます。",
                "削除確認", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    _viewModel.SelectedItem.Value = selectedItem;
                    await _viewModel.DeleteAsync();
                    dgFieldSettings.ItemsSource = _viewModel.FieldSettings;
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

        protected override void OnClosed(EventArgs e)
        {
            _viewModel.Dispose();
            base.OnClosed(e);
        }
    }
}
