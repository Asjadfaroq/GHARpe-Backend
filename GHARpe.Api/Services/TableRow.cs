namespace GHARpe.Api.Services;

public class TableRow
{
    public Dictionary<string, string> Columns { get; set; } = new();
    
    public string GetValue(string columnName)
    {
        return Columns.TryGetValue(columnName, out var value) ? value : string.Empty;
    }
    
    public void SetValue(string columnName, string value)
    {
        Columns[columnName] = value;
    }
} 