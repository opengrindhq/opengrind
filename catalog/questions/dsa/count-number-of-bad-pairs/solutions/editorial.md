## Check every pair

Whether a pair is bad depends on both of its positions, so no single value tells you anything alone.

The simplest way is to check them all. For each pair, work out the position gap `j - i` and the value gap `nums[j] - nums[i]`. If they differ, the pair is bad.

The picture below walks the first example, `nums = [1, 2, 9, 4]`. The grid beside the list has a cell for every pair: the row is the earlier position, the column the later one. A good pair turns green, and a bad one is crossed out.

<figure data-figure="compare-gaps"></figure>

It is correct, because no pair is skipped. But each check settles only one cell. With 100,000 values there are about 5 billion cells. That is O(n²) time and O(1) space, which is too slow. We need a way to settle many pairs at once.

## Count matches of value minus position

Good pairs are the easier ones to spot. In a good pair, the value rises by exactly as much as the position:

`nums[j] - nums[i] = j - i`

Each side mixes both positions. Move everything about `j` to the left and everything about `i` to the right:

`nums[j] - j = nums[i] - i`

Now each side needs only one position. Call it the key: the value minus its position. A pair is good exactly when its two keys are equal.

The picture below works out each key on the same list. Each value is a tower of blocks, and its position takes that many off the top. Watch the towers at positions 0, 1 and 3: each has one block left.

<figure data-figure="take-off-position"></figure>

So we don't have to compare gaps. For each position, we only need to know how many earlier positions had the same key. Keep a count for each key as you go, and one look gives that number.

Walk the list once. For each position:

1. Work out its key.
2. Read how many earlier positions had that key, and add that to the good pairs.
3. Raise the key's count by one, and move on.

At the end, take the good pairs from all `n × (n - 1) / 2` pairs. Every pair is good or bad, so the rest are bad.

The picture below runs this. Watch the grid: one look now settles a whole column.

<figure data-figure="count-keys"></figure>

Finding a count by its key like this uses a hash map, a table that finds a value by its key.

### Why nothing is missed

Every pair has an earlier position and a later one. When the walk reaches the later one, the earlier one is already counted. So each good pair is added exactly once, in the later position's column.

Add the whole count, not just one. In `[4, 5, 6]` every key is 4, so the last position makes two good pairs. Adding only one for it leaves 1 bad pair, but the answer is 0.

The sign matters too. In `[5, 4, 3, 2, 1]` the value plus the position is always 5, so adding the position calls every pair good. All 10 pairs are bad.

### Cost

Each position needs one read and one write of a count. Both take constant time on average, so this is O(n) time. The table holds one count for each different key, up to n of them, so it is O(n) space.

The answer can reach 4,999,950,000. That doesn't fit in 32 bits, so keep the total and the good pairs in 64-bit integers.
