namespace SearchApi.Model;

public class SearchRequest
{
    public string[] Query { get; set; } = Array.Empty<string>();
    public int? MaxAmount { get; set; } = 20; // null = all
    public bool CaseSensitive { get; set; } = true;
}