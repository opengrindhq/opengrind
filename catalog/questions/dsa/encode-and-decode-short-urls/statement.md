A web address is called a URL. Write a class that turns a long URL into a short string, and turns that short string back into the URL.

Implement the class `Codec`:

- `Codec()` makes an object with nothing encoded yet.
- `encode(long_url)` returns a short string that stands for `long_url`.
- `decode(short_url)` returns the URL that `short_url` stands for, exactly as it was given to `encode`.

You choose what the short strings look like. Only the URLs that come back are checked. A short string must keep working after other URLs are encoded.

The same URL may be encoded more than once. Those calls may return the same short string or different ones, but each must decode to that URL.

The picture shows the calls of the third example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= long_url.length <= 10^4`
- Every `long_url` is a valid URL. It may hold characters outside plain English, such as `é`.
- `decode` is only called with strings that `encode` returned from this same object.
- There are at most 1000 calls to `encode` and `decode` in total.
