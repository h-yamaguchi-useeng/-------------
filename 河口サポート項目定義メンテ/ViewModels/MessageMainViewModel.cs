using System.Collections.ObjectModel;
using System.Reactive.Linq;
using Reactive.Bindings;
using Reactive.Bindings.Extensions;
using System.Reactive.Disposables;
using 河口サポート項目定義メンテ.Models.Entities;
using 河口サポート項目定義メンテ.Models.Repositories;

namespace 河口サポート項目定義メンテ.ViewModels
{
    public class MessageMainViewModel : IDisposable
    {
        private readonly CompositeDisposable _disposables = new();
        private readonly IMessageRepository _repository;

        // 検索条件
        public ReactiveProperty<string> SearchMessageKb { get; }
        public ReactiveProperty<string> SearchMessage { get; }

        // 一覧データ
        public ObservableCollection<MessageEntity> Messages { get; } = new();

        // 選択項目
        public ReactiveProperty<MessageEntity?> SelectedItem { get; }

        // レコード件数表示
        public ReactiveProperty<string> RecordCountText { get; }

        // コマンド
        public AsyncReactiveCommand SearchCommand { get; }
        public ReactiveCommand NewCommand { get; }
        public ReactiveCommand EditCommand { get; }
        public AsyncReactiveCommand DeleteCommand { get; }

        // イベント（View側で処理）
        public event Action? OnNewRequested;
        public event Action<MessageEntity>? OnEditRequested;
        public event Action? OnDataChanged;

        public MessageMainViewModel() : this(new MessageRepository()) { }

        public MessageMainViewModel(IMessageRepository repository)
        {
            _repository = repository;

            SearchMessageKb = new ReactiveProperty<string>(string.Empty).AddTo(_disposables);
            SearchMessage = new ReactiveProperty<string>(string.Empty).AddTo(_disposables);
            SelectedItem = new ReactiveProperty<MessageEntity?>().AddTo(_disposables);
            RecordCountText = new ReactiveProperty<string>("0 件").AddTo(_disposables);

            SearchCommand = new AsyncReactiveCommand().AddTo(_disposables);
            SearchCommand.Subscribe(async _ => await SearchAsync());

            NewCommand = new ReactiveCommand().AddTo(_disposables);
            NewCommand.Subscribe(_ => OnNewRequested?.Invoke());

            EditCommand = SelectedItem
                .Select(x => x != null)
                .ToReactiveCommand()
                .AddTo(_disposables);
            EditCommand.Subscribe(_ =>
            {
                if (SelectedItem.Value != null)
                    OnEditRequested?.Invoke(SelectedItem.Value);
            });

            DeleteCommand = SelectedItem
                .Select(x => x != null)
                .ToAsyncReactiveCommand()
                .AddTo(_disposables);
            DeleteCommand.Subscribe(async _ => await DeleteAsync());
        }

        public async Task SearchAsync()
        {
            try
            {
                var results = await _repository.SearchMessagesAsync(
                    string.IsNullOrWhiteSpace(SearchMessageKb.Value) ? null : SearchMessageKb.Value,
                    string.IsNullOrWhiteSpace(SearchMessage.Value) ? null : SearchMessage.Value);

                Messages.Clear();
                foreach (var item in results)
                {
                    Messages.Add(item);
                }

                RecordCountText.Value = $"{Messages.Count} 件";
            }
            catch (Exception ex)
            {
                throw new Exception($"検索中にエラーが発生しました: {ex.Message}", ex);
            }
        }

        public async Task DeleteAsync()
        {
            if (SelectedItem.Value == null) return;

            try
            {
                await _repository.DeleteMessageAsync(SelectedItem.Value.MessageKb);
                await SearchAsync();
                OnDataChanged?.Invoke();
            }
            catch (Exception ex)
            {
                throw new Exception($"削除中にエラーが発生しました: {ex.Message}", ex);
            }
        }

        public void Dispose()
        {
            _disposables.Dispose();
        }
    }
}
