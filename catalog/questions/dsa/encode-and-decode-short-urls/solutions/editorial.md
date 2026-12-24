## Hand out a new number for each URL

A short string is too short to hold a long URL. So decode can't rebuild the URL from the string alone. The object has to remember it.

That gives the outline. On `encode`, store the URL under a short string. On `decode`, look that string up. A hash map does this: it stores a value under a key and finds it again in one step on average. Here the key is the short string and the value is the URL.

One choice is left. What should the short string be?

### Cut it from the URL?

The first idea is to take a piece of the URL, such as its last six characters. Then encode has nothing to invent.

The picture below runs that on two URLs that end the same way. Watch the stored entry when the second URL arrives.

<figure data-figure="cut-name"></figure>

Both URLs got the same short string, and a key in a map can hold only one value. The second URL replaced the first.

A longer piece doesn't fix it. Two URLs can share that piece too, whichever one you choose.

### Give it a new number

Nothing says the short string must come from the URL. It is only a name, and a name has one job: to be different from every other name.

A counter does that. The first URL gets `tiny/1`, the next `tiny/2`, and so on. We don't even need a separate counter, because the number of stored entries tells us how many names are used.

The picture below runs this on the third example. Watch each new name land in an entry of its own, even when a URL comes back.

<figure data-figure="numbered"></figure>

### Why it is correct

Entries are only added, never removed or changed. So each encode finds one more entry than the last one did, and its number has never been used. No URL can overwrite another.

Decode is called only with a string that encode returned. Encode stored the URL under that string before returning it, so the entry is there and holds the right URL.

Two near-misses break this:

- **One remembered URL.** Keeping only the latest URL works while each decode follows its encode. In the test `two-urls-different-tails`, the shop URL is decoded after the news URL was encoded, and the news URL comes back.
- **A number taken from the URL.** The length of the URL is a number too, but two URLs can be equally long. In the second example both have 16 characters, so the second replaces the first.

### Cost

Encode does one insert and decode does one lookup. Each is O(1) on average, counting a URL as one item. Reading or copying the text of a URL takes time in proportion to its length.

After `n` calls to `encode` the map holds `n` entries, so the space is O(n) URLs. A repeated URL is stored again each time. That is allowed here, and it saves checking whether the URL was seen before.
