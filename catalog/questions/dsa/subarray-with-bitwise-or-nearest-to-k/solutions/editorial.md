## Try every subarray

We want an OR as near `k` as possible, but it can land above `k` or below it. We can't tell from the numbers which part comes nearest.

The simplest way is to measure every part. Pick a start, `left`. Make the part one number longer at a time and keep its OR in `cur`. Adding a number takes one operation: `cur |= nums[right]`. Then compare the distance `|k - cur|` with the best so far.

The picture below does this for `[4, 2, 10, 9]` with `k = 13`. Each grid has a cell for every part. Watch the values repeat inside a column.

<figure data-figure="every-part"></figure>

No part is skipped, so the answer is right. But `n` numbers have `n × (n + 1) / 2` parts. For 100,000 numbers that is about 5 billion. The time is O(n²), which is too slow. The space is O(1).

It is tempting to stop extending once the OR passes `k`, since it can only grow. That is safe only after measuring that first OR above `k`. For `[6, 1]` with `k = 4`, the 6 is over, yet it is the nearest: the answer is 2.

## Keep the distinct ORs of the parts ending at each position

Look at one column of the OR grid: all the parts that end at the same number. Read the last column from the bottom up, and the ORs are 9, 11, 11 and 15. The picture below shows them in binary.

<figure data-figure="last-column"></figure>

**Making a part longer never turns a bit off.** So its OR either stays the same or gains at least one bit. Numbers up to 10⁹ have at most 30 bits, and every number here has at least one bit on. So the parts that end at one position have at most 30 different ORs, however many parts there are.

Now we need those few values without looking at every part. They come from the position before. A part that ends at the current number `x` is one of two things:

- `x` alone
- a part that ended one position earlier, with `x` added, so its OR is the old value OR `x`

So keep a short list, `ors`. For each `x`, start a new list with `x`, then add `v | x` for every old value `v`. Drop the repeats, and measure what is left against `k`.

The picture below runs this on the same list. The blue cell is `x`. Watch the 10 arrive: one value turns up twice, and one copy goes.

<figure data-figure="carry-values"></figure>

### Why nothing is missed

Every part ends somewhere, and its OR is in `ors` when we reach that number. Dropping a repeat is safe. Two parts with the same OR, both ending here, will still match after any later number is added to both.

Repeats are also easy to find. The list runs from the shortest part to the longest, and a value never comes back once a bit is gained. So equal values sit side by side, and we only compare each value with the last one kept.

Don't forget `x` alone. For `[7]` there is no earlier part to extend, so without it nothing is ever measured.

### Cost

Let V be the largest number, so it has about log V bits. Each of the `n` numbers is ORed into at most 30 values, so the time is O(n log V). For 100,000 numbers that is about 3 million ORs, not 5 billion parts. Only two short lists are kept, so the space is O(log V).
