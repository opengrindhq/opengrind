## Try every interval

`X` and `Y` can be any integers, so there is no end to the intervals we could pick. We can't score them all.

Most of them repeat each other, though. Sliding an end through a gap with no values in it changes nothing. So the values themselves are enough to try as ends. We add one more end, one past the largest value, so that an interval can also miss everything.

For each pair of ends, count the values inside. The rest are outside, and the score is `inside - outside`. Keep the largest and the smallest score.

The picture below runs this on `[4, 2, 4, 7]`. Watch which intervals score the same, and what they have in common.

<figure data-figure="every-interval"></figure>

`[2, 7]` and `[2, 8]` both hold all four values, and both score 4. `[2, 4]`, `[4, 7]` and `[4, 8]` cover different stretches, but each holds three values and scores 2.

This is correct, but slow. With `n` different values there are about `n²/2` pairs of ends, and each one counts through all `n` values. That is O(n³) time. The list of ends takes O(n) space.

## Whole array or empty interval

The grid of scores showed it: the score depends on how many values are inside, never on which ones. With `k` values inside, `n - k` are outside, so the score is `k - (n - k) = 2k - n`.

Each extra value inside raises the score by 2. So the largest score needs the largest count, and the smallest score needs the smallest count. What are the most and the fewest values an interval can hold?

- **All of them.** Take `X` as the smallest value and `Y` as the largest. Every value lies between them, so the score is `n`.
- **None of them.** Put the whole interval above the largest value. Every value is outside, so the score is `-n`.

The picture below shows both on the same four values, with the score for every count.

<figure data-figure="all-or-none"></figure>

Both intervals exist for every array, whatever its values are. So the answer is always `[n, -n]`, and the code never looks at a value.

### Why nothing beats them

There are only `n` values. A score above `n` would need more than `n` of them inside. A score below `-n` would need more than `n` outside. Neither can happen.

Two near-misses are worth knowing. The first puts the interval on the most common value only. On `[4, 1, 3, 2]` every value appears once, so it reports a largest score of -2. The interval `[1, 4]` scores 4.

The second uses only the array's own values as ends. Then every interval holds at least one value. On `[-5]` it reports a smallest score of 1, but `[0, 0]` misses the -5 and scores -1.

### Cost

Reading the length of the array is one step, so this is O(1) time and O(1) space.
