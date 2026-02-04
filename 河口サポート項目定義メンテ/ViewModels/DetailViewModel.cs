using System.Collections.ObjectModel;
using Reactive.Bindings;
using Reactive.Bindings.Extensions;
using System.Reactive.Disposables;
using 河口サポート項目定義メンテ.Models.Entities;
using 河口サポート項目定義メンテ.Models.Repositories;

namespace 河口サポート項目定義メンテ.ViewModels
{
    public class DetailViewModel : IDisposable
    {
        private readonly CompositeDisposable _disposables = new();
        private readonly IKoumokuRepository _repository;

        public bool IsNewMode { get; private set; }
        private string? _originalFieldName;

        // 項目定義
        public ReactiveProperty<string> FieldName { get; }
        public ReactiveProperty<string> LabelTitle { get; }
        public ReactiveProperty<string> Help { get; }
        public ReactiveProperty<string> CharLength { get; }
        public ReactiveProperty<string> MaxValue { get; }
        public ReactiveProperty<string> MinValue { get; }
        public ReactiveProperty<string> DigitLength { get; }
        public ReactiveProperty<string> Format { get; }
        public ReactiveProperty<string> Align { get; }
        public ReactiveProperty<string> ImeMode { get; }
        public ReactiveProperty<string> DropDownStyle { get; }
        public ReactiveProperty<bool> HalfLabel { get; }
        public ReactiveProperty<bool> MultiLabel { get; }
        public ReactiveProperty<bool> WildLabel { get; }
        public ReactiveProperty<bool> ZeroPaddingFlg { get; }

        // 入力チェック一覧
        public ObservableCollection<InputCheckEntity> InputChecks { get; } = new();

        // モード表示
        public ReactiveProperty<string> ModeText { get; }

        // コマンド
        public ReactiveCommand AddCheckCommand { get; }
        public ReactiveCommand<InputCheckEntity> DeleteCheckCommand { get; }
        public AsyncReactiveCommand SaveCommand { get; }
        public ReactiveCommand CancelCommand { get; }

        // イベント
        public event Action<bool>? OnCloseRequested;

        public DetailViewModel() : this(new KoumokuRepository()) { }

        public DetailViewModel(IKoumokuRepository repository)
        {
            _repository = repository;

            FieldName = new ReactiveProperty<string>(string.Empty).AddTo(_disposables);
            LabelTitle = new ReactiveProperty<string>(string.Empty).AddTo(_disposables);
            Help = new ReactiveProperty<string>(string.Empty).AddTo(_disposables);
            CharLength = new ReactiveProperty<string>("0").AddTo(_disposables);
            MaxValue = new ReactiveProperty<string>(string.Empty).AddTo(_disposables);
            MinValue = new ReactiveProperty<string>(string.Empty).AddTo(_disposables);
            DigitLength = new ReactiveProperty<string>(string.Empty).AddTo(_disposables);
            Format = new ReactiveProperty<string>(string.Empty).AddTo(_disposables);
            Align = new ReactiveProperty<string>(string.Empty).AddTo(_disposables);
            ImeMode = new ReactiveProperty<string>(string.Empty).AddTo(_disposables);
            DropDownStyle = new ReactiveProperty<string>(string.Empty).AddTo(_disposables);
            HalfLabel = new ReactiveProperty<bool>(false).AddTo(_disposables);
            MultiLabel = new ReactiveProperty<bool>(false).AddTo(_disposables);
            WildLabel = new ReactiveProperty<bool>(false).AddTo(_disposables);
            ZeroPaddingFlg = new ReactiveProperty<bool>(false).AddTo(_disposables);
            ModeText = new ReactiveProperty<string>("新規登録モード").AddTo(_disposables);

            AddCheckCommand = new ReactiveCommand().AddTo(_disposables);
            AddCheckCommand.Subscribe(_ => AddInputCheck());

            DeleteCheckCommand = new ReactiveCommand<InputCheckEntity>().AddTo(_disposables);
            DeleteCheckCommand.Subscribe(item => DeleteInputCheck(item));

            SaveCommand = new AsyncReactiveCommand().AddTo(_disposables);
            SaveCommand.Subscribe(async _ => await SaveAsync());

            CancelCommand = new ReactiveCommand().AddTo(_disposables);
            CancelCommand.Subscribe(_ => OnCloseRequested?.Invoke(false));
        }

        public void InitializeForNew()
        {
            IsNewMode = true;
            _originalFieldName = null;
            ModeText.Value = "新規登録モード";
            ClearFields();
        }

        public async Task InitializeForEditAsync(string fieldName)
        {
            IsNewMode = false;
            _originalFieldName = fieldName;
            ModeText.Value = "編集モード";

            var fieldSetting = await _repository.GetFieldSettingAsync(fieldName);
            if (fieldSetting != null)
            {
                FieldName.Value = fieldSetting.FieldName;
                LabelTitle.Value = fieldSetting.LabelTitle;
                Help.Value = fieldSetting.Help;
                CharLength.Value = fieldSetting.CharLength.ToString();
                MaxValue.Value = fieldSetting.MaxValue;
                MinValue.Value = fieldSetting.MinValue;
                DigitLength.Value = fieldSetting.DigitLength;
                Format.Value = fieldSetting.Format;
                Align.Value = fieldSetting.Align;
                ImeMode.Value = fieldSetting.ImeMode;
                DropDownStyle.Value = fieldSetting.DropDownStyle;
                HalfLabel.Value = fieldSetting.HalfLabel;
                MultiLabel.Value = fieldSetting.MultiLabel;
                WildLabel.Value = fieldSetting.WildLabel;
                ZeroPaddingFlg.Value = fieldSetting.ZeroPaddingFlg;
            }

            var inputChecks = await _repository.GetInputChecksAsync(fieldName);
            InputChecks.Clear();
            foreach (var check in inputChecks)
            {
                InputChecks.Add(check);
            }
        }

        private void ClearFields()
        {
            FieldName.Value = string.Empty;
            LabelTitle.Value = string.Empty;
            Help.Value = string.Empty;
            CharLength.Value = "0";
            MaxValue.Value = string.Empty;
            MinValue.Value = string.Empty;
            DigitLength.Value = string.Empty;
            Format.Value = string.Empty;
            Align.Value = string.Empty;
            ImeMode.Value = string.Empty;
            DropDownStyle.Value = string.Empty;
            HalfLabel.Value = false;
            MultiLabel.Value = false;
            WildLabel.Value = false;
            ZeroPaddingFlg.Value = false;
            InputChecks.Clear();
        }

        private void AddInputCheck()
        {
            InputChecks.Add(new InputCheckEntity
            {
                ProgramId = string.Empty,
                FieldName = FieldName.Value,
                DisplayOnly = false,
                Required = false
            });
        }

        private void DeleteInputCheck(InputCheckEntity item)
        {
            InputChecks.Remove(item);
        }

        public string? Validate()
        {
            if (string.IsNullOrWhiteSpace(FieldName.Value))
                return "項目名は必須です。";

            if (!int.TryParse(CharLength.Value, out var charLength) || charLength < 0)
                return "桁数は0以上の整数を入力してください。";

            if (IsNewMode && InputChecks.Count == 0)
                return "新規登録時は最低1件の入力チェック定義が必要です。";

            foreach (var check in InputChecks)
            {
                if (string.IsNullOrWhiteSpace(check.ProgramId))
                    return "入力チェックのプログラムIDは必須です。";
            }

            // プログラムIDの重複チェック
            var programIds = InputChecks.Select(x => x.ProgramId).ToList();
            if (programIds.Count != programIds.Distinct().Count())
                return "同じプログラムIDが重複しています。";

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
                var fieldSetting = new FieldSettingEntity
                {
                    FieldName = FieldName.Value,
                    LabelTitle = LabelTitle.Value,
                    Help = Help.Value,
                    CharLength = int.TryParse(CharLength.Value, out var cl) ? cl : 0,
                    MaxValue = MaxValue.Value,
                    MinValue = MinValue.Value,
                    DigitLength = DigitLength.Value,
                    Format = Format.Value,
                    Align = Align.Value,
                    ImeMode = ImeMode.Value,
                    DropDownStyle = DropDownStyle.Value,
                    HalfLabel = HalfLabel.Value,
                    MultiLabel = MultiLabel.Value,
                    WildLabel = WildLabel.Value,
                    ZeroPaddingFlg = ZeroPaddingFlg.Value
                };

                var inputChecks = InputChecks.ToList();

                await _repository.SaveWithTransactionAsync(fieldSetting, inputChecks, IsNewMode);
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
