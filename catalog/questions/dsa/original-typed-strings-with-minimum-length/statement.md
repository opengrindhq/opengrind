Riley types on a keyboard where holding a key down repeats its letter. The screen shows `word`.

Each letter Riley meant to type appears on the screen one or more times in a row. So the text Riley meant may be `word` itself, or a shorter text.

<figure data-figure="question"></figure>

Count the different texts Riley may have meant that have at least `k` letters. If there are none, return 0.

The count can be very large, so return it modulo 1,000,000,007.

## Constraints

- `1 <= word.length <= 5 * 10^5`
- `word` contains only lowercase English letters.
- `1 <= k <= 2000`
