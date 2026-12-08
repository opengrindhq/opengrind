Design a pair of methods that shorten web addresses and restore them. In this problem a web address is called a URL.

Implement the class `Codec` with two methods:

- `encode(long_url)` returns a short string that stands for the URL.
- `decode(short_url)` returns the original URL, for a short string that this same object returned from `encode`.

There is no rule for how the short string looks. What matters is the round trip: decoding a short string must give back exactly the URL that was encoded. If the same URL is encoded twice, the two calls may return the same short string or different ones; each must decode to that URL.

## Constraints

- `1 <= length of a URL <= 10^4`
- Every URL is a valid URL.
- `decode` is only called with strings that `encode` returned for this object.
- At most 1000 calls to `encode` and `decode` are made in total.
