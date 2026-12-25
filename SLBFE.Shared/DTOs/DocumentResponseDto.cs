using SLBFE.Shared.Enums;

public class DocumentResponseDto
{
    public int? Id { get; set; }

    public string DocumentType { get; set; } = "";

    public DocumentStatus Status { get; set; }

    public bool HasFile { get; set; }

    public string? ViewUrl { get; set; }

    public string? DownloadUrl { get; set; }


    // 👇 UI LAYER HELPERS (NEW)
    public string StatusColor => Status switch
    {
        DocumentStatus.Approved => "green",
        DocumentStatus.Pending => "orange",
        DocumentStatus.Rejected => "red",
        DocumentStatus.NotUploaded => "gray",
        _ => "gray"
    };

    public string StatusText => Status.ToString();
}