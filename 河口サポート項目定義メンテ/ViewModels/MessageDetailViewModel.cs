using Reactive.Bindings;
using Reactive.Bindings.Extensions;
using System.Reactive.Disposables;
using 河口サポート項目定義メンテ.Models.Entities;
using 河口サポート項目定義メンテ.Models.Repositories;

namespace 河口サポート項目定義メンテ.ViewModels
{
    public class MessageDetailViewModel : IDisposable
    {
        private readonly CompositeDisposable _disposables = new();
        private readonly IMessageRepository _repository;

        public bool IsNewMode { get; private set; }
        private string? _originalMessageKb;

        // メッセージ定義
        public ReactiveProperty<string> MessageKb { get; }
        public ReactiveProperty<string> Message { get; }
        public ReactiveProperty<string> MessageTitle { get; }
        public ReactiveProperty<string> MessageIcon { get; }
        public ReactiveProperty<string> ButtonType { get; }
        public ReactiveProperty<string> DefaultButton { get; }

        // モード表示
        public ReactiveProperty<string> ModeText { get; }

        // コマンド
        public AsyncReactiveCommand SaveCommand { get; }
        public ReactiveCommand CancelCommand { get; }

        // イベント
        public event Action<bool>? OnCloseRequested;

        // コンボボックス選択肢
        public string[] IconOptions { get; } = new[] { "Warning", "Information", "Question", "Error" };
        public string[] ButtonTypeOptions { get; } = new[] { "OK", "YesNo", "YesNoCancel" };

        public MessageDetailViewModel() : this(new MessageRepository()) { }

        public MessageDetailViewModel(IMessageRepository repository)
        {
            _repository = repository;

            MessageKb = new ReactiveProperty<string>(string.Empty).AddTo(_disposables);
            Message = new ReactiveProperty<string>(string.Empty).AddTo(_disposables);
            MessageTitle = new ReactiveProperty<string>(string.Empty).AddTo(_disposables);
            MessageIcon = new ReactiveProperty<string>("Warning").AddTo(_disposables);
            ButtonType = new ReactiveProperty<string>("OK").AddTo(_disposables);
            DefaultButton = new ReactiveProperty<string>(string.Empty).AddTo(_disposables);
            ModeText = new ReactiveProperty<string>("新規登録モード").AddTo(_disposables);

            SaveCommand = new AsyncReactiveCommand().AddTo(_disposables);
            SaveCommand.Subscribe(async _ => await SaveAsync());

            CancelCommand = new ReactiveCommand().AddTo(_disposables);
            CancelCommand.Subscribe(_ => OnCloseRequested?.Invoke(false));
        }

        public void InitializeForNew()
        {
            IsNewMode = true;
            _originalMessageKb = null;
            ModeText.Value = "新規登録モード";
            ClearFields();
        }

        public async Task InitializeForEditAsync(string messageKb)
        {
            IsNewMode = false;
            _originalMessageKb = messageKb;
            ModeText.Value = "編集モード";

            var message = await _repository.GetMessageAsync(messageKb);
            if (message != null)
            {
                MessageKb.Value = message.MessageKb;
                Message.Value = message.Message;
                MessageTitle.Value = message.MessageTitle;
                MessageIcon.Value = message.MessageIcon;
                ButtonType.Value = message.ButtonType;
                DefaultButton.Value = message.DefaultButton ?? string.Empty;
            }
        }

        private void ClearFields()
        {
            MessageKb.Value = string.Empty;
            Message.Value = string.Empty;
            MessageTitle.Value = string.Empty;
            MessageIcon.Value = "Warning";
            ButtonType.Value = "OK";
            DefaultButton.Value = string.Empty;
        }

        public string? Validate()
        {
            if (string.IsNullOrWhiteSpace(MessageKb.Value))
                return "メッセージ区分は必須です。";

            if (string.IsNullOrWhiteSpace(Message.Value))
                return "メッセージは必須です。";

            if (string.IsNullOrWhiteSpace(MessageTitle.Value))
                return "メッセージタイトルは必須です。";

            if (string.IsNullOrWhiteSpace(MessageIcon.Value))
                return "アイコンは必須です。";

            if (string.IsNullOrWhiteSpace(ButtonType.Value))
                return "ボタンタイプは必須です。";

            return null;
        }

        public async Task SaveAsync()
        {
            var validationError = Validate();
            if (validationError != null)
            {
                throw new InvalidOperationException(validationError);
            }

            try
            {
                var entity = new MessageEntity
                {
                    MessageKb = MessageKb.Value,
                    Message = Message.Value,
                    MessageTitle = MessageTitle.Value,
                    MessageIcon = MessageIcon.Value,
                    ButtonType = ButtonType.Value,
                    DefaultButton = string.IsNullOrWhiteSpace(DefaultButton.Value) ? null : DefaultButton.Value
                };

                if (IsNewMode)
                {
                    await _repository.InsertMessageAsync(entity);
                }
                else
                {
                    await _repository.UpdateMessageAsync(entity);
                }

                OnCloseRequested?.Invoke(true);
            }
            catch (Exception ex)
            {
                throw new Exception($"保存中にエラーが発生しました: {ex.Message}", ex);
            }
        }

        public void Dispose()
        {
            _disposables.Dispose();
        }
    }
}
