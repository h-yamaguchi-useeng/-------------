using 河口サポート項目定義メンテ.Models.Entities;

namespace 河口サポート項目定義メンテ.Models.Repositories
{
    public interface IKoumokuRepository
    {
        // 一覧取得
        Task<List<FieldSettingEntity>> SearchFieldSettingsAsync(string? programId, string? fieldName, string? label);

        // 項目定義取得
        Task<FieldSettingEntity?> GetFieldSettingAsync(string fieldName);

        // 入力チェック一覧取得
        Task<List<InputCheckEntity>> GetInputChecksAsync(string fieldName);

        // 項目定義登録
        Task InsertFieldSettingAsync(FieldSettingEntity entity);

        // 項目定義更新
        Task UpdateFieldSettingAsync(FieldSettingEntity entity);

        // 入力チェック登録
        Task InsertInputCheckAsync(InputCheckEntity entity);

        // 入力チェック削除（項目名指定で全削除）
        Task DeleteInputChecksByFieldNameAsync(string fieldName);

        // 項目定義削除
        Task DeleteFieldSettingAsync(string fieldName);

        // トランザクション付き保存（項目定義＋入力チェック一括）
        Task SaveWithTransactionAsync(FieldSettingEntity fieldSetting, List<InputCheckEntity> inputChecks, bool isNew);

        // トランザクション付き削除
        Task DeleteWithTransactionAsync(string fieldName);
    }
}
