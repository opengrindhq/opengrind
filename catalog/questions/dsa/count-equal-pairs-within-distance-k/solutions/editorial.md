## Check every pair within reach

Two positions pair up when they hold equal numbers and sit at most `k` apart. So each position can only pair with the `k` positions after it.

The simplest way is to check those one by one. For each `i`, compare `code[i]` with `code[j]` for every `j` from `i + 1` up to `i + k`. Add one to the count when they are equal.

The picture below runs this on the fourth example, where `k` is 3. The grid beside the numbers has a cell for every pair: the row is the earlier position, the column the later one. Watch how every blank cell needs its own comparison.

<figure data-figure="one-by-one"></figure>

No close pair is skipped, so the count is correct. But each position is compared with up to `k` others. That is O(n × k) time and O(1) space. With 100,000 numbers and an equally large `k`, it is about 5 billion comparisons, which is too slow.

## Count the last k positions

Look at it from the later position, `j`. Its partners are the equal numbers among the `k` positions just before it. We don't need to know where they are, only how many there are.

So keep a hash map, a lookup from a key to a value. Here the key is a number, and the value is how many times it appears in the last `k` positions. One look at `code[j]` in the map gives all of its partners at once.

Moving to the next position changes little. At most one old number becomes too far back, and one new number joins. Each position `j` takes three steps:

1. Position `j - k - 1` is now too far back. If it exists, take its number out of the map.
2. Look up `code[j]` and add what the map says to the answer.
3. Put `code[j]` into the map, for the positions after it.

The picture below runs this on the same example. Each step stops right after the look, before `code[j]` goes in. Watch position 3: the map says 5 → 2, so one look counts two pairs. At position 5, two far 5s have already left the map, so only one partner is found.

<figure data-figure="last-k"></figure>

The stretch of `k` positions moves along the list with `j`, so this is called a sliding window. A map from each value to its count is called a frequency map.

### Why it's correct

At the moment of the look, the map holds exactly the positions from `j - k` to `j - 1`. Those are the only earlier positions close enough to `j`. Every pair has one later position, so it is counted once, when `j` reaches that position.

The edge is easy to get wrong. Position `j - k` is exactly `k` back, and it still counts. Removing it before the look misses that pair. On `code = [5, 1, 5]` with `k = 2`, that mistake returns 0, but the answer is 1.

The order matters too. If `code[j]` goes in before the look, each position counts itself as a partner.

### Cost

Each number goes into the map once and leaves at most once. Each of those takes constant time on average, so this is O(n) time. The map can hold an entry for every different number, so it is O(n) space.

The answer can pass what 32 bits hold. With 100,000 equal numbers and a large `k`, it is almost 5 billion. Keep the count in a 64-bit integer in C++ and Java.
