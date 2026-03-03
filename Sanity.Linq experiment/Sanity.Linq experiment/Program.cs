using Sanity.Linq;
using Sanity.Linq_experiment;

var options = new SanityOptions
{
    ApiVersion = "v2026-03-03",
    Dataset = "production",
    ProjectId = "w2me8ee0",
    UseCdn = true,
};

var sanity = new SanityDataContext(options);

var docs = sanity.DocumentSet<Doc>();

var totalNumberOfDocs = await docs.CountAsync();
var publishedRecently = await docs.Where(d => d.SanityCreatedAt < DateTime.UtcNow.AddDays(-31)).ToListAsync();
Console.WriteLine(totalNumberOfDocs.ToString());
Console.WriteLine(string.Join("\n", publishedRecently.Select(d => d.Name + ", " + d.Slug?.Current)));
Console.WriteLine(docs.Where(d => d.SanityCreatedAt < DateTime.UtcNow.AddDays(-31)).GetSanityQuery());
Console.WriteLine(sanity.DocumentSet<Form>().Select(f => new { f.Name }).GetSanityQuery());

var client = new SanityClient(options);
var result = await client.FetchAsync<List<Form>>("*[_type==\"form\"]");
Console.WriteLine(string.Join(", ", result.Result.Select(x => x.Name)));