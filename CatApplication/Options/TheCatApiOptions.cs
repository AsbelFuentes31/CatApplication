namespace CatApplication.Options
{
    public class TheCatApiOptions
    {
        public const string SectionName = "TheCatApi";
        public string BaseUrl {  get; set; } = string.Empty;
        public string? ApiKey { get; set; }
    }
}
