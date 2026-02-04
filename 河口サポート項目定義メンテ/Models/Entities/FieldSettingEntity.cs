namespace 河口サポート項目定義メンテ.Models.Entities
{
    public class FieldSettingEntity
    {
        public string FieldName { get; set; } = string.Empty;
        public string LabelTitle { get; set; } = string.Empty;
        public bool HalfLabel { get; set; }
        public string Help { get; set; } = string.Empty;
        public bool MultiLabel { get; set; }
        public bool WildLabel { get; set; }
        public int CharLength { get; set; }
        public string MaxValue { get; set; } = string.Empty;
        public string MinValue { get; set; } = string.Empty;
        public string DigitLength { get; set; } = string.Empty;
        public bool ZeroPaddingFlg { get; set; }
        public string ImeMode { get; set; } = string.Empty;
        public string Format { get; set; } = string.Empty;
        public string DropDownStyle { get; set; } = string.Empty;
        public string Align { get; set; } = string.Empty;

        // 一覧表示用（入力チェック件数）
        public int CheckCount { get; set; }
    }
}
