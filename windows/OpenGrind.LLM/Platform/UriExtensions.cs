namespace OpenGrind.LLM;

internal static class UriExtensions
{
    extension(Uri url)
    {
        /// Foundation's `url.appending(path:)`: the path is joined to the URL's own with one slash, whether or not the URL ended
        /// in one. The query a URL carries is dropped, as it is there when the path comes before the query.
        public Uri AppendingPath(string path)
        {
            var builder = new UriBuilder(url) { Query = "" };
            var basePath = builder.Path.TrimEnd('/');
            builder.Path = basePath + "/" + path.TrimStart('/');
            return builder.Uri;
        }

        /// `url.query()` without the leading `?`; null when there is none.
        public string? QueryText => url.Query.Length > 1 ? url.Query[1..] : null;
    }
}
