namespace Sanity.Linq_experiment;

using Newtonsoft.Json;
using Sanity.Linq;
using Sanity.Linq.CommonTypes;

public class Form
{
    // Use of JsonProperty to serialize to Sanity _id field.
    [JsonProperty("_id")]
    public required string FormId { get; set; }

    // Type field is also required
    [JsonProperty("_type")]
    public string DocumentType => "form";

    public string? Name { get; set; }

    public string? Language { get; set; }

    public SanitySlug? Slug { get; set; }

    [Include]
    public SanityReference<Doc>? Parent { get; set; }
}