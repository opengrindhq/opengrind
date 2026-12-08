## Derive the short string from the URL

Take a few characters from the URL, for example its last six, and use them as the key. This is quick, but two different URLs can share those characters, such as two addresses that both end in the same path. The second one then overwrites the first, and decoding the first returns the wrong URL.

## Keep only the most recent URL

Store one URL and return the same short string every time. Decoding then returns the newest URL, so any older short string gives the wrong answer as soon as a second URL is encoded.

## Hand out a new number for each URL

The short string doesn't need to mean anything. It only needs to be different from every other short string the object has handed out, and to find its URL again. A counter does both. On each `encode`, build the short string from how many URLs are stored so far, store the pair in a map, and return the short string. `decode` looks it up.

Take the calls `encode("https://shop.test/cart")`, then `encode("https://news.test/today")`, then `decode("tiny/1")`. The first encode stores `tiny/1` with the shop address. The second stores `tiny/2` with the news address. Decoding `tiny/1` finds the shop address, which is the original.

Each call is O(1) on average, since a map lookup or insert takes constant time on average. The table takes O(n) space for n URLs encoded.
