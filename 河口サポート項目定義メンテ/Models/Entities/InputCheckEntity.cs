namespace 河口サポート項目定義メンテ.Models.Entities
{
    public class InputCheckEntity
    {
        public string ProgramId { get; set; } = string.Empty;
        public string FieldName { get; set; } = string.Empty;
        public bool DisplayOnly { get; set; }
        public bool Required { get; set; }
        public string Exists { get; set; } = string.Empty;
        public string ExistsSetData { get; set; } = string.Empty;
        public string Accepted { get; set; } = string.Empty;
        public string Before { get; set; } = string.Empty;
        public string After { get; set; } = string.Empty;
        public string SearchButton { get; set; } = string.Empty;
    }
}
