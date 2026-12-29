## Try every triplet

XOR mixes three values into one, and different picks often give the same result. So counting the picks doesn't count the results.

The direct way is to make them all. Go through every `i <= j <= k`, XOR the three values, and put each result in a set. A set keeps one copy of each, so its size is the answer.

The picture below runs this on `[3, 1, 4, 2]`. Each step fixes `i` and `j`, then tries every `k` from `j` on. The boxes run from 0 to 9. Watch which ones get a colour.

<figure data-figure="every-triplet"></figure>

Letting `j` start at `i`, and `k` at `j`, matters. A position may be picked more than once, and that is how a value from the list comes out alone.

This is correct, but a list of `n` values has about `n³ / 6` triplets. For 100,000 values that is over 160 trillion. The time is O(n³). The set holds at most `2n` results, as the next part shows, so the space is O(n).

## Count the values below the next power of two

Look at the boxes again. The results filled 0 to 7 with no gap, and stopped. Two questions are left: why do they stop there, and why is nothing missing?

First, the order of the list doesn't matter. XOR gives the same result in any order, so `i <= j <= k` only means "any three values, repeats allowed". And the values are always 1 to `n`. So the answer depends on `n` alone.

### Why the results stop

XOR compares numbers in binary, one column at a time. A column with an odd number of 1s gives 1, and an even number gives 0. The picture below does this for 3, 1 and 4.

<figure data-figure="xor-columns"></figure>

A column that is 0 in every value stays 0 in every result. **So no result can reach the smallest power of two above `n`.** For `n = 4` that is 8.

### Why nothing is missing

Now we need three picks for each result below that limit. The next picture finds them for `n = 4`.

<figure data-figure="every-value"></figure>

The same picks work for any `n` of 3 or more:

- **A value in the list:** pick it three times.
- **Zero:** pick 1, 2 and 3.
- **A value above `n`:** pick the largest power of two in the list first. Then make what is left from two smaller values.

The last case needs care when the list is longer. The picture below makes 13 from the values 1 to 9.

<figure data-figure="past-the-list"></figure>

So the other two picks are 1 and "what is left, XOR 1". Both are below the first pick, so both are in the list. One case breaks this: when exactly 1 is left, its partner would be 0. Then pick 2 and 3, since 2 XOR 3 = 1.

### The small lists

Making 0 took a 1, a 2 and a 3. With `n = 1` or `n = 2` there is no 3. The picture below tries every triplet of `[2, 1]`.

<figure data-figure="two-values"></figure>

Only the values in the list come out, so the answer is `n`. Without this check, `n = 1` returns 2 instead of 1. The test `single` catches it.

The limit must also be above `n`, not equal to it. For `n = 4` it is 8. Stopping at 4 fails `example-2`.

### In code

If `n` is 1 or 2, return `n`. Otherwise count the binary digits of `n` and shift 1 left by that many places. For `n = 4`, binary 100 has three digits, and `1 << 3` is 8.

### Cost

The code reads only the length of the list. That is O(1) time and O(1) space.
