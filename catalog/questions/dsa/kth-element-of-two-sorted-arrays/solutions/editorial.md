## Merge until the kth

Each array is sorted, but the kth value of the two together could be in either one. Its position in its own array tells you little.

The simplest way is to build the merged order one value at a time. The smallest value not yet taken is at the front of `a` or the front of `b`. Take the smaller front, and stop at the kth.

The picture below takes the first seven values of the fourth example. Watch where the blue values sit in each array.

<figure data-figure="walk"></figure>

This is correct, because everything not yet taken is at least as big as the value we take. When one array runs out, keep taking from the other.

It takes `k` steps, so O(k) time, and O(1) space. Here `k` can reach 20,000, which is fast enough to pass. But every step moves by only one value.

## Binary search for the cut

Look at the last step of that walk. The seven values were 3 from the front of `a` and 4 from the front of `b`. The order they came in doesn't matter. If we knew the 3, we would know all seven values, and the largest of them is the answer.

So there is one number to find: how many values `a` gives. Call it `i`. Then `b` must give the other `j = k - i`.

One comparison tells us which way a guess is wrong. Compare the next value in `a`, `a[i]`, with the last value taken from `b`, `b[j - 1]`.

- **`a[i]` is smaller.** We left it behind and took something bigger, so `a` gave too few. Giving even fewer keeps the same mistake.
- **`a[i]` is not smaller.** Then `a` gave enough. Taking more from `a` would only trade `b[j - 1]` for a value at least as big.

Either way, one comparison rules out every choice on one side. So try the middle choice each time, and about half of them go. This is binary search, on how many to take.

Some counts are ruled out before the first try. `b` can't give more values than it has. So `a` must give at least `k - n`, where `n` is the length of `b`. And `a` can't give more than all it has, or more than `k`. Searching between those limits never reads past the end of an array.

The table below holds every choice for the same seven values. The first step applies the limits. After that, watch which rows each comparison crosses out.

<figure data-figure="search"></figure>

### Why the last row is right

Each crossed-out row was too few, or gave more than `a` needs to give. The row that is left is the smallest count that is enough. One less was too few, so the last value taken from `a` is smaller than the next one in `b`. That is the other check, and it comes for free. If one less was never possible, `a` gave nothing or `b` gave everything, and there is nothing to compare.

### Two traps

When `a` gives enough, keep that row: set `high = i`, not `i - 1`. It may be the answer.

A similar method compares two values, then throws away the front of one array. Only the front with the smaller value is safe to drop. Dropping the other one returns 3 on `swapped-halving-trap`, where the answer is 7.

### Cost

If `a` is longer than `b`, the code swaps them, so it searches the shorter one. Its `m` values give at most `m + 1` choices, and each comparison removes about half. That is O(log(min(m, n))) time. For 10,000 values it is at most 14 comparisons. Only a few numbers are kept, so space is O(1).
