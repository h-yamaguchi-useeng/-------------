using Npgsql;
using 河口サポート項目定義メンテ.Models.Entities;
using 河口サポート項目定義メンテ.Services;

namespace 河口サポート項目定義メンテ.Models.Repositories
{
    public class KoumokuRepository : IKoumokuRepository
    {
        public async Task<List<FieldSettingEntity>> SearchFieldSettingsAsync(string? programId, string? fieldName, string? label)
        {
            var results = new List<FieldSettingEntity>();

            await using var conn = DatabaseService.CreateConnection();
            await conn.OpenAsync();

            var sql = @"
                SELECT
                    fs.field_name,
                    fs.label_title,
                    fs.half_label,
                    fs.help,
                    fs.multi_label,
                    fs.wild_label,
                    fs.char_length,
                    fs.max_value,
                    fs.min_value,
                    fs.digit_length,
                    fs.zero_padding_flg,
                    fs.ime_mode,
                    fs.format,
                    fs.drop_down_style,
                    fs.align,
                    COUNT(ic.program_id) as check_count
                FROM sys_japan_field_setting fs
                LEFT JOIN sys_input_check ic
                    ON fs.field_name = ic.field_name
                WHERE
                    (@programId::text IS NULL OR ic.program_id = @programId)
                    AND (@fieldName::text IS NULL OR fs.field_name LIKE '%' || @fieldName || '%')
                    AND (@label::text IS NULL OR fs.label_title LIKE '%' || @label || '%')
                GROUP BY
                    fs.field_name, fs.label_title, fs.half_label, fs.help,
                    fs.multi_label, fs.wild_label, fs.char_length, fs.max_value,
                    fs.min_value, fs.digit_length, fs.zero_padding_flg, fs.ime_mode,
                    fs.format, fs.drop_down_style, fs.align
                ORDER BY fs.field_name";

            await using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@programId", (object?)programId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@fieldName", (object?)fieldName ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@label", (object?)label ?? DBNull.Value);

            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                results.Add(MapToFieldSettingEntity(reader));
            }

            return results;
        }

        public async Task<FieldSettingEntity?> GetFieldSettingAsync(string fieldName)
        {
            await using var conn = DatabaseService.CreateConnection();
            await conn.OpenAsync();

            var sql = "SELECT * FROM sys_japan_field_setting WHERE field_name = @fieldName";
            await using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@fieldName", fieldName);

            await using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return MapToFieldSettingEntity(reader);
            }
            return null;
        }

        public async Task<List<InputCheckEntity>> GetInputChecksAsync(string fieldName)
        {
            var results = new List<InputCheckEntity>();

            await using var conn = DatabaseService.CreateConnection();
            await conn.OpenAsync();

            var sql = "SELECT * FROM sys_input_check WHERE field_name = @fieldName ORDER BY program_id";
            await using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@fieldName", fieldName);

            await using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                results.Add(MapToInputCheckEntity(reader));
            }

            return results;
        }

        public async Task InsertFieldSettingAsync(FieldSettingEntity entity)
        {
            await using var conn = DatabaseService.CreateConnection();
            await conn.OpenAsync();
            await InsertFieldSettingInternalAsync(conn, null, entity);
        }

        public async Task UpdateFieldSettingAsync(FieldSettingEntity entity)
        {
            await using var conn = DatabaseService.CreateConnection();
            await conn.OpenAsync();
            await UpdateFieldSettingInternalAsync(conn, null, entity);
        }

        public async Task InsertInputCheckAsync(InputCheckEntity entity)
        {
            await using var conn = DatabaseService.CreateConnection();
            await conn.OpenAsync();
            await InsertInputCheckInternalAsync(conn, null, entity);
        }

        public async Task DeleteInputChecksByFieldNameAsync(string fieldName)
        {
            await using var conn = DatabaseService.CreateConnection();
            await conn.OpenAsync();
            await DeleteInputChecksByFieldNameInternalAsync(conn, null, fieldName);
        }

        public async Task DeleteFieldSettingAsync(string fieldName)
        {
            await using var conn = DatabaseService.CreateConnection();
            await conn.OpenAsync();

            var sql = "DELETE FROM sys_japan_field_setting WHERE field_name = @fieldName";
            await using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@fieldName", fieldName);
            await cmd.ExecuteNonQueryAsync();
        }

        public async Task SaveWithTransactionAsync(FieldSettingEntity fieldSetting, List<InputCheckEntity> inputChecks, bool isNew)
        {
            await using var conn = DatabaseService.CreateConnection();
            await conn.OpenAsync();
            await using var transaction = await conn.BeginTransactionAsync();

            try
            {
                if (isNew)
                {
                    await InsertFieldSettingInternalAsync(conn, transaction, fieldSetting);
                }
                else
                {
                    await UpdateFieldSettingInternalAsync(conn, transaction, fieldSetting);
                    await DeleteInputChecksByFieldNameInternalAsync(conn, transaction, fieldSetting.FieldName);
                }

                foreach (var inputCheck in inputChecks)
                {
                    inputCheck.FieldName = fieldSetting.FieldName;
                    await InsertInputCheckInternalAsync(conn, transaction, inputCheck);
                }

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task DeleteWithTransactionAsync(string fieldName)
        {
            await using var conn = DatabaseService.CreateConnection();
            await conn.OpenAsync();
            await using var transaction = await conn.BeginTransactionAsync();

            try
            {
                await DeleteInputChecksByFieldNameInternalAsync(conn, transaction, fieldName);

                var sql = "DELETE FROM sys_japan_field_setting WHERE field_name = @fieldName";
                await using var cmd = new NpgsqlCommand(sql, conn);
                cmd.Transaction = transaction;
                cmd.Parameters.AddWithValue("@fieldName", fieldName);
                await cmd.ExecuteNonQueryAsync();

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private async Task InsertFieldSettingInternalAsync(NpgsqlConnection conn, NpgsqlTransaction? transaction, FieldSettingEntity entity)
        {
            var sql = @"
                INSERT INTO sys_japan_field_setting (
                    field_name, label_title, half_label, help, multi_label,
                    wild_label, char_length, max_value, min_value, digit_length,
                    zero_padding_flg, ime_mode, format, drop_down_style, align
                ) VALUES (
                    @fieldName, @labelTitle, @halfLabel, @help, @multiLabel,
                    @wildLabel, @charLength, @maxValue, @minValue, @digitLength,
                    @zeroPaddingFlg, @imeMode, @format, @dropDownStyle, @align
                )";

            await using var cmd = new NpgsqlCommand(sql, conn);
            if (transaction != null) cmd.Transaction = transaction;

            cmd.Parameters.AddWithValue("@fieldName", entity.FieldName);
            cmd.Parameters.AddWithValue("@labelTitle", entity.LabelTitle ?? string.Empty);
            cmd.Parameters.AddWithValue("@halfLabel", entity.HalfLabel);
            cmd.Parameters.AddWithValue("@help", entity.Help ?? string.Empty);
            cmd.Parameters.AddWithValue("@multiLabel", entity.MultiLabel);
            cmd.Parameters.AddWithValue("@wildLabel", entity.WildLabel);
            cmd.Parameters.AddWithValue("@charLength", entity.CharLength);
            cmd.Parameters.AddWithValue("@maxValue", entity.MaxValue ?? string.Empty);
            cmd.Parameters.AddWithValue("@minValue", entity.MinValue ?? string.Empty);
            cmd.Parameters.AddWithValue("@digitLength", entity.DigitLength ?? string.Empty);
            cmd.Parameters.AddWithValue("@zeroPaddingFlg", entity.ZeroPaddingFlg);
            cmd.Parameters.AddWithValue("@imeMode", entity.ImeMode ?? string.Empty);
            cmd.Parameters.AddWithValue("@format", entity.Format ?? string.Empty);
            cmd.Parameters.AddWithValue("@dropDownStyle", entity.DropDownStyle ?? string.Empty);
            cmd.Parameters.AddWithValue("@align", entity.Align ?? string.Empty);

            await cmd.ExecuteNonQueryAsync();
        }

        private async Task UpdateFieldSettingInternalAsync(NpgsqlConnection conn, NpgsqlTransaction? transaction, FieldSettingEntity entity)
        {
            var sql = @"
                UPDATE sys_japan_field_setting SET
                    label_title = @labelTitle,
                    half_label = @halfLabel,
                    help = @help,
                    multi_label = @multiLabel,
                    wild_label = @wildLabel,
                    char_length = @charLength,
                    max_value = @maxValue,
                    min_value = @minValue,
                    digit_length = @digitLength,
                    zero_padding_flg = @zeroPaddingFlg,
                    ime_mode = @imeMode,
                    format = @format,
                    drop_down_style = @dropDownStyle,
                    align = @align
                WHERE field_name = @fieldName";

            await using var cmd = new NpgsqlCommand(sql, conn);
            if (transaction != null) cmd.Transaction = transaction;

            cmd.Parameters.AddWithValue("@fieldName", entity.FieldName);
            cmd.Parameters.AddWithValue("@labelTitle", entity.LabelTitle ?? string.Empty);
            cmd.Parameters.AddWithValue("@halfLabel", entity.HalfLabel);
            cmd.Parameters.AddWithValue("@help", entity.Help ?? string.Empty);
            cmd.Parameters.AddWithValue("@multiLabel", entity.MultiLabel);
            cmd.Parameters.AddWithValue("@wildLabel", entity.WildLabel);
            cmd.Parameters.AddWithValue("@charLength", entity.CharLength);
            cmd.Parameters.AddWithValue("@maxValue", entity.MaxValue ?? string.Empty);
            cmd.Parameters.AddWithValue("@minValue", entity.MinValue ?? string.Empty);
            cmd.Parameters.AddWithValue("@digitLength", entity.DigitLength ?? string.Empty);
            cmd.Parameters.AddWithValue("@zeroPaddingFlg", entity.ZeroPaddingFlg);
            cmd.Parameters.AddWithValue("@imeMode", entity.ImeMode ?? string.Empty);
            cmd.Parameters.AddWithValue("@format", entity.Format ?? string.Empty);
            cmd.Parameters.AddWithValue("@dropDownStyle", entity.DropDownStyle ?? string.Empty);
            cmd.Parameters.AddWithValue("@align", entity.Align ?? string.Empty);

            await cmd.ExecuteNonQueryAsync();
        }

        private async Task InsertInputCheckInternalAsync(NpgsqlConnection conn, NpgsqlTransaction? transaction, InputCheckEntity entity)
        {
            var sql = @"
                INSERT INTO sys_input_check (
                    program_id, field_name, display_only, required, exists,
                    exists_set_data, accepted, before, after, search_button
                ) VALUES (
                    @programId, @fieldName, @displayOnly, @required, @exists,
                    @existsSetData, @accepted, @before, @after, @searchButton
                )";

            await using var cmd = new NpgsqlCommand(sql, conn);
            if (transaction != null) cmd.Transaction = transaction;

            cmd.Parameters.AddWithValue("@programId", entity.ProgramId);
            cmd.Parameters.AddWithValue("@fieldName", entity.FieldName);
            cmd.Parameters.AddWithValue("@displayOnly", entity.DisplayOnly);
            cmd.Parameters.AddWithValue("@required", entity.Required);
            cmd.Parameters.AddWithValue("@exists", entity.Exists ?? string.Empty);
            cmd.Parameters.AddWithValue("@existsSetData", entity.ExistsSetData ?? string.Empty);
            cmd.Parameters.AddWithValue("@accepted", entity.Accepted ?? string.Empty);
            cmd.Parameters.AddWithValue("@before", entity.Before ?? string.Empty);
            cmd.Parameters.AddWithValue("@after", entity.After ?? string.Empty);
            cmd.Parameters.AddWithValue("@searchButton", entity.SearchButton ?? string.Empty);

            await cmd.ExecuteNonQueryAsync();
        }

        private async Task DeleteInputChecksByFieldNameInternalAsync(NpgsqlConnection conn, NpgsqlTransaction? transaction, string fieldName)
        {
            var sql = "DELETE FROM sys_input_check WHERE field_name = @fieldName";
            await using var cmd = new NpgsqlCommand(sql, conn);
            if (transaction != null) cmd.Transaction = transaction;
            cmd.Parameters.AddWithValue("@fieldName", fieldName);
            await cmd.ExecuteNonQueryAsync();
        }

        private FieldSettingEntity MapToFieldSettingEntity(NpgsqlDataReader reader)
        {
            return new FieldSettingEntity
            {
                FieldName = reader.GetString(reader.GetOrdinal("field_name")),
                LabelTitle = reader.IsDBNull(reader.GetOrdinal("label_title")) ? string.Empty : reader.GetString(reader.GetOrdinal("label_title")),
                HalfLabel = reader.IsDBNull(reader.GetOrdinal("half_label")) ? false : reader.GetBoolean(reader.GetOrdinal("half_label")),
                Help = reader.IsDBNull(reader.GetOrdinal("help")) ? string.Empty : reader.GetString(reader.GetOrdinal("help")),
                MultiLabel = reader.IsDBNull(reader.GetOrdinal("multi_label")) ? false : reader.GetBoolean(reader.GetOrdinal("multi_label")),
                WildLabel = reader.IsDBNull(reader.GetOrdinal("wild_label")) ? false : reader.GetBoolean(reader.GetOrdinal("wild_label")),
                CharLength = reader.IsDBNull(reader.GetOrdinal("char_length")) ? 0 : Convert.ToInt32(reader.GetDecimal(reader.GetOrdinal("char_length"))),
                MaxValue = reader.IsDBNull(reader.GetOrdinal("max_value")) ? string.Empty : reader.GetString(reader.GetOrdinal("max_value")),
                MinValue = reader.IsDBNull(reader.GetOrdinal("min_value")) ? string.Empty : reader.GetString(reader.GetOrdinal("min_value")),
                DigitLength = reader.IsDBNull(reader.GetOrdinal("digit_length")) ? string.Empty : reader.GetString(reader.GetOrdinal("digit_length")),
                ZeroPaddingFlg = reader.IsDBNull(reader.GetOrdinal("zero_padding_flg")) ? false : reader.GetBoolean(reader.GetOrdinal("zero_padding_flg")),
                ImeMode = reader.IsDBNull(reader.GetOrdinal("ime_mode")) ? string.Empty : reader.GetString(reader.GetOrdinal("ime_mode")),
                Format = reader.IsDBNull(reader.GetOrdinal("format")) ? string.Empty : reader.GetString(reader.GetOrdinal("format")),
                DropDownStyle = reader.IsDBNull(reader.GetOrdinal("drop_down_style")) ? string.Empty : reader.GetString(reader.GetOrdinal("drop_down_style")),
                Align = reader.IsDBNull(reader.GetOrdinal("align")) ? string.Empty : reader.GetString(reader.GetOrdinal("align")),
                CheckCount = reader.FieldCount > 15 && !reader.IsDBNull(reader.GetOrdinal("check_count"))
                    ? Convert.ToInt32(reader.GetInt64(reader.GetOrdinal("check_count")))
                    : 0
            };
        }

        private InputCheckEntity MapToInputCheckEntity(NpgsqlDataReader reader)
        {
            return new InputCheckEntity
            {
                ProgramId = reader.GetString(reader.GetOrdinal("program_id")),
                FieldName = reader.GetString(reader.GetOrdinal("field_name")),
                DisplayOnly = reader.IsDBNull(reader.GetOrdinal("display_only")) ? false : reader.GetBoolean(reader.GetOrdinal("display_only")),
                Required = reader.IsDBNull(reader.GetOrdinal("required")) ? false : reader.GetBoolean(reader.GetOrdinal("required")),
                Exists = reader.IsDBNull(reader.GetOrdinal("exists")) ? string.Empty : reader.GetString(reader.GetOrdinal("exists")),
                ExistsSetData = reader.IsDBNull(reader.GetOrdinal("exists_set_data")) ? string.Empty : reader.GetString(reader.GetOrdinal("exists_set_data")),
                Accepted = reader.IsDBNull(reader.GetOrdinal("accepted")) ? string.Empty : reader.GetString(reader.GetOrdinal("accepted")),
                Before = reader.IsDBNull(reader.GetOrdinal("before")) ? string.Empty : reader.GetString(reader.GetOrdinal("before")),
                After = reader.IsDBNull(reader.GetOrdinal("after")) ? string.Empty : reader.GetString(reader.GetOrdinal("after")),
                SearchButton = reader.IsDBNull(reader.GetOrdinal("search_button")) ? string.Empty : reader.GetString(reader.GetOrdinal("search_button"))
            };
        }
    }
}
