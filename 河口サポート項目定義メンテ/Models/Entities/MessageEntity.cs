namespace 河口サポート項目定義メンテ.Models.Entities
{
    public class MessageEntity
    {
        public string MessageKb { get; set; } = string.Empty;       // 主キー: メッセージ区分
        public string Message { get; set; } = string.Empty;         // メッセージ本文
        public string MessageTitle { get; set; } = string.Empty;    // メッセージタイトル
        public string MessageIcon { get; set; } = string.Empty;     // アイコン
        public string ButtonType { get; set; } = string.Empty;      // ボタンタイプ
        public string? DefaultButton { get; set; }                   // デフォルトボタン（nullable）
    }
}
