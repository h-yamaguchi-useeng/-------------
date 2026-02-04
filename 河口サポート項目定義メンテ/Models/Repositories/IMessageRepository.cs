using 河口サポート項目定義メンテ.Models.Entities;

namespace 河口サポート項目定義メンテ.Models.Repositories
{
    public interface IMessageRepository
    {
        // 一覧検索（前後曖昧検索）
        Task<List<MessageEntity>> SearchMessagesAsync(string? messageKb, string? message);

        // 単一取得
        Task<MessageEntity?> GetMessageAsync(string messageKb);

        // 登録
        Task InsertMessageAsync(MessageEntity entity);

        // 更新
        Task UpdateMessageAsync(MessageEntity entity);

        // 削除
        Task DeleteMessageAsync(string messageKb);
    }
}
