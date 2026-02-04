using System.Collections.ObjectModel;
using System.Reactive.Linq;
using Reactive.Bindings;
using Reactive.Bindings.Extensions;
using System.Reactive.Disposables;
using 河口サポート項目定義メンテ.Models.Entities;
using 河口サポート項目定義メンテ.Models.Repositories;

namespace 河口サポート項目定義メンテ.ViewModels
{
    public class MainViewModel : IDisposable
    {
        private readonly CompositeDisposable _disposables = new();
        private readonly IKoumokuRepository _repository;

        // 検索条件
        public ReactiveProperty<string> SearchProgramId { get; }
        public ReactiveProperty<string> SearchFieldName { get; }
        public ReactiveProperty<string> SearchLabel { get; }

        // 一覧データ
        public ObservableCollection<FieldSettingEntity> FieldSettings { get; } = new();

        // 選択項目
        public ReactiveProperty<FieldSettingEntity?> SelectedItem { get; }

        // レコード件数表示
        public ReactiveProperty<string> RecordCountText { get; }

        // コマンド
        public AsyncReactiveCommand SearchCommand { get; }
        public ReactiveCommand NewCommand { get; }
        public ReactiveCommand EditCommand { get; }
        public AsyncReactiveCommand DeleteCommand { get; }

        // イベント（View側で処理）
        public event Action? OnNewRequested;
        public event Action<FieldSettingEntity>? OnEditRequested;
        public event Action? OnDataChanged;

        public MainViewModel() : this(new KoumokuRepository()) { }

        public MainViewModel(IKoumokuRepository repository)
        {
            _repository = repository;

            SearchProgramId = new ReactiveProperty<string>(string.Empty).AddTo(_disposables);
            SearchFieldName = new ReactiveProperty<string>(string.Empty).AddTo(_disposables);
            SearchLabel = new ReactiveProperty<string>(string.Empty).AddTo(_disposables);
            SelectedItem = new ReactiveProperty<FieldSettingEntity?>().AddTo(_disposables);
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
                var results = await _repository.SearchFieldSettingsAsync(
                    string.IsNullOrWhiteSpace(SearchProgramId.Value) ? null : SearchProgramId.Value,
                    string.IsNullOrWhiteSpace(SearchFieldName.Value) ? null : SearchFieldName.Value,
                    string.IsNullOrWhiteSpace(SearchLabel.Value) ? null : SearchLabel.Value);

                FieldSettings.Clear();
                foreach (var item in results)
                {
                    FieldSettings.Add(item);
                }

                RecordCountText.Value = $"{FieldSettings.Count} 件";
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
                await _repository.DeleteWithTransactionAsync(SelectedItem.Value.FieldName);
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
