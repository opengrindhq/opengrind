## Measure against every value

Every answer depends on the whole list, and there are as many answers as values. The hard part is not reading the whole list again for each one.

The simplest way does read it again. Take one value `x`, add up `|x - y|` for every value `y`, and store the total. A value's distance to itself is 0, so leaving it in does no harm.

The picture below runs this on `[1, 2, 4, 5, 7]`. Each value fills that many squares of its row, so a distance is a run of squares you can count. Watch how every answer goes through every row again.

<figure data-figure="every-gap"></figure>

This is correct, because no distance is skipped. But 100,000 values need 10 billion distances. That is O(n²) time, which is too slow. Beyond the result, it needs O(1) space.

## Split at the position

The list is sorted, so no value before position `i` is above `x`, and no value after it is below `x`. That settles the sign of every difference, and we can add each side up in one go.

- **Before `i`:** the total distance is `i × x` minus the sum of the values there.
- **After `i`:** it is the sum of the values there minus `(n - i - 1) × x`.

Each side needs only its count and its sum. The counts come from `i`. We carry the left sum along: after each position it grows by one value. The right sum is what remains of the whole total once the left sum and `x` are taken out. A sum of everything before a position is called a prefix sum.

The picture below runs this on the same list. Each product is a block of rows, all `x` squares wide. The rows above `x` don't fill their block, and the blue squares are what's missing. The rows below `x` fill theirs, and the orange squares are what's left over.

<figure data-figure="two-blocks"></figure>

The answers are the same five as before, but no squares were counted one by one. Each step used two sums and two counts.

### Why it's correct

Every other position is either before `i` or after it, so each distance is counted once. Equal values need no special case. Their distance is 0 on either side, and each copy still adds to the count and to the sum.

Three slips are close to this code:

- **One absolute value around the whole sum.** `|n × x - total|` lets the two sides cancel. On `[1, 4, 6]` it gives 1 for the middle position, but the answer is 3 + 2 = 5.
- **Counting each distinct value once.** On `[2, 2, 5]` the last position gets 3, but both 2s count, so the answer is 6.
- **Adding `x` to the left sum too early.** The left sum must hold only the values before `i` when the answer is worked out. On `[1, 2]` the early version returns `[-1, -3]`, but the answer is `[1, 1]`.

### Cost

One pass adds up the whole list, and one more works out the answers with a few sums at each position. That is O(n) time. Beyond the result, only a few numbers are kept, so the extra space is O(1). The result itself takes O(n).
