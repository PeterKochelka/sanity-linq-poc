using Sanity.Linq;
using Sanity.Linq.CommonTypes;

namespace Sanity.Linq_experiment;

public class Doc : SanityDocument
{
    public Doc() : base() { }

    public string? Name { get; set; }

    public string? Language { get; set; }

    public SanitySlug? Slug { get; set; }

    [Include]
    public SanityReference<Doc>? Parent { get; set; }
}