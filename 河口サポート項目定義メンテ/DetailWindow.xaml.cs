using System.Windows;
using System.Windows.Controls;
using 河口サポート項目定義メンテ.Models.Entities;
using 河口サポート項目定義メンテ.ViewModels;

namespace 河口サポート項目定義メンテ
{
    public partial class DetailWindow : Window
    {
        private readonly DetailViewModel _viewModel;

        public DetailWindow()
        {
            InitializeComponent();

            _viewModel = new DetailViewModel();
            DataContext = _viewModel;

            _viewModel.OnCloseRequested += OnCloseRequested;
        }

        public void InitializeForNew()
        {
            _viewModel.InitializeForNew();
        }

        public async Task InitializeForEditAsync(string fieldName)
        {
            await _viewModel.InitializeForEditAsync(fieldName);
        }

        private void OnCloseRequested(bool result)
        {
            DialogResult = result;
            Close();
        }

        private void BtnDeleteCheck_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is InputCheckEntity entity)
            {
                _viewModel.DeleteCheckCommand.Execute(entity);
            }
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

        private void BtnFormatHelp_Click(object sender, RoutedEventArgs e)
        {
            var helpText = @"【フォーマット設定ヘルプ】

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
■ コントロール種別を決定する設定
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
N          : 数値項目（カンマあり）
D:書式     : 日付（例: D:YYYY/MM/DD, D:YYYY/MM）
T:書式     : 時間（例: T:HH:mm:ss, T:HH:mm）
C:値=ラベル : チェックボックス
R:値1=ラベル1|値2=ラベル2 : ラジオボタン
P          : パスワード（固定）
F          : フリーテキスト（制限なし）

※ 上記の設定は単独で使用し、下記の書式設定とは併用不可

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
■ テキストボックス用書式（組み合わせ可能）
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
【半角】        【全角】        【説明】
A               Ａ              大文字アルファベット（A～Z）
a               ａ              小文字アルファベット（a～z）
K               Ｋ              カタカナ（促音・拗音の小書き表記あり）
N               Ｎ              カタカナ（促音・拗音の小書き表記なし）
9               ９              数字（0～9）
#               ＃              数字関連記号（0～9、+-$%¥,.）
@               ＠              記号
S               -               空白文字
J               -               ひらがな（促音・拗音の小書き表記あり）
G               -               ひらがな（促音・拗音の小書き表記なし）
Z               -               すべての全角文字
^               -               指定書式に含まれない全ての文字
H               -               すべての半角文字
¥               -               エスケープ・シーケンス

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
■ よく使われる組み合わせ例
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
N              : 数値項目（カンマあり）※最も一般的
9              : 数値のみ（カンマなし）
D:YYYY/MM/DD   : 日付（年/月/日）
A9             : 大文字英数字
Aa9@           : 英数字記号（大小文字）
^ＫＮ９         : 全角カナ・数字（半角数字も許可）
K              : カタカナのみ

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
■ フォーマット未設定の場合の初期値
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
^ＡａＫＮ９(日本語＋記号 以外は半角しか入力不可)
";

            var helpWindow = new Window
            {
                Title = "フォーマット設定ヘルプ",
                Width = 600,
                Height = 650,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Owner = this,
                ResizeMode = ResizeMode.CanResize
            };

            var scrollViewer = new ScrollViewer
            {
                Margin = new Thickness(16),
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto
            };

            var textBlock = new TextBlock
            {
                Text = helpText,
                FontFamily = new System.Windows.Media.FontFamily("Consolas, MS Gothic, Meiryo"),
                FontSize = 13,
                TextWrapping = TextWrapping.Wrap
            };

            scrollViewer.Content = textBlock;
            helpWindow.Content = scrollViewer;
            helpWindow.ShowDialog();
        }

        protected override void OnClosed(EventArgs e)
        {
            _viewModel.Dispose();
            base.OnClosed(e);
        }
    }
}
