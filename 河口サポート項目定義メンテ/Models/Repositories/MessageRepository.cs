using Npgsql;
using 河口サポート項目定義メンテ.Models.Entities;
using 河口サポート項目定義メンテ.Services;

namespace 河口サポート項目定義メンテ.Models.Repositories
{
    public class MessageRepository : IMessageRepository
    {
        public async Task<List<MessageEntity>> SearchMessagesAsync(string? messageKb, string? message)
        {
            var results = new List<MessageEntity>();

            await using var conn = DatabaseService.CreateConnection();
            await conn.OpenAsync();

            var sql = @"
                SELECT
                    message_kb,
                    message,
                    message_title,
                    message_icon,
                    button_type,
                    default_button
                FROM sys_message
                WHERE
                    (@messageKb::text IS NULL OR message_kb LIKE '%' || @messageKb || '%')
                    AND (@message::text IS NULL OR message LIKE '%' || @message || '%')
                ORDER BY message_kb";

            await using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@messageKb", (object?)messageKb ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@message", (object?)message ?? DBNull.Value);

            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                results.Add(MapToMessageEntity(reader));
            }

            return results;
        }

        public async Task<MessageEntity?> GetMessageAsync(string messageKb)
        {
            await using var conn = DatabaseService.CreateConnection();
            await conn.OpenAsync();

            var sql = "SELECT * FROM sys_message WHERE message_kb = @messageKb";
            await using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@messageKb", messageKb);

            await using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return MapToMessageEntity(reader);
            }
            return null;
        }

        public async Task InsertMessageAsync(MessageEntity entity)
        {
            await using var conn = DatabaseService.CreateConnection();
            await conn.OpenAsync();

            var sql = @"
                INSERT INTO sys_message (
                    message_kb, message, message_title, message_icon, button_type, default_button
                ) VALUES (
                    @messageKb, @message, @messageTitle, @messageIcon, @buttonType, @defaultButton
                )";

            await using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@messageKb", entity.MessageKb);
            cmd.Parameters.AddWithValue("@message", entity.Message);
            cmd.Parameters.AddWithValue("@messageTitle", entity.MessageTitle);
            cmd.Parameters.AddWithValue("@messageIcon", entity.MessageIcon);
            cmd.Parameters.AddWithValue("@buttonType", entity.ButtonType);
            cmd.Parameters.AddWithValue("@defaultButton", (object?)entity.DefaultButton ?? DBNull.Value);

            await cmd.ExecuteNonQueryAsync();
        }

        public async Task UpdateMessageAsync(MessageEntity entity)
        {
            await using var conn = DatabaseService.CreateConnection();
            await conn.OpenAsync();

            var sql = @"
                UPDATE sys_message SET
                    message = @message,
                    message_title = @messageTitle,
                    message_icon = @messageIcon,
                    button_type = @buttonType,
                    default_button = @defaultButton
                WHERE message_kb = @messageKb";

            await using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@messageKb", entity.MessageKb);
            cmd.Parameters.AddWithValue("@message", entity.Message);
            cmd.Parameters.AddWithValue("@messageTitle", entity.MessageTitle);
            cmd.Parameters.AddWithValue("@messageIcon", entity.MessageIcon);
            cmd.Parameters.AddWithValue("@buttonType", entity.ButtonType);
            cmd.Parameters.AddWithValue("@defaultButton", (object?)entity.DefaultButton ?? DBNull.Value);

            await cmd.ExecuteNonQueryAsync();
        }

        public async Task DeleteMessageAsync(string messageKb)
        {
            await using var conn = DatabaseService.CreateConnection();
            await conn.OpenAsync();

            var sql = "DELETE FROM sys_message WHERE message_kb = @messageKb";
            await using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@messageKb", messageKb);
            await cmd.ExecuteNonQueryAsync();
        }

        private MessageEntity MapToMessageEntity(NpgsqlDataReader reader)
        {
            return new MessageEntity
            {
                MessageKb = reader.GetString(reader.GetOrdinal("message_kb")),
                Message = reader.IsDBNull(reader.GetOrdinal("message")) ? string.Empty : reader.GetString(reader.GetOrdinal("message")),
                MessageTitle = reader.IsDBNull(reader.GetOrdinal("message_title")) ? string.Empty : reader.GetString(reader.GetOrdinal("message_title")),
                MessageIcon = reader.IsDBNull(reader.GetOrdinal("message_icon")) ? string.Empty : reader.GetString(reader.GetOrdinal("message_icon")),
                ButtonType = reader.IsDBNull(reader.GetOrdinal("button_type")) ? string.Empty : reader.GetString(reader.GetOrdinal("button_type")),
                DefaultButton = reader.IsDBNull(reader.GetOrdinal("default_button")) ? null : reader.GetString(reader.GetOrdinal("default_button"))
            };
        }
    }
}
