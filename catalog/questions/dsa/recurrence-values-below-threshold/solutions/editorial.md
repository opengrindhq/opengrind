## Start over for every position

Every running value is made from the one before it. So how do we get the running value at position `i`?

The plain way reuses nothing. For each position, set the running value back to 0 and apply the rule from the first entry up to that position. Then compare the result with `k`.

The picture below does this for `a = [2, 3, 1, 4]`, with `b = 1`, `k = 4` and `m = 7`. Watch the orange cells, which an earlier row had already worked out.

<figure data-figure="start-over"></figure>

This is correct, because each row follows the rule exactly. But position `i` takes `i + 1` steps, so `n` entries take about n²/2 steps. That is O(n²) time. For 100,000 entries it is 5 billion steps, which is too slow. Beyond the answer, it keeps only a few numbers, so the extra space is O(1).

## Use the previous running value

Look at any two neighbouring rows of that grid. The lower one repeats the whole row above, then takes one more step. **That step reads only the last number of the row above: the previous running value.**

So don't set the running value back to 0. Keep it, and each entry needs one step:

1. `total` is the entry times the running value, plus `b`.
2. The new running value is `total % m`, the remainder.
3. If it is at most `k`, add it to the answer.

The picture below runs this on the same example. The crossed-out cells are the work saved.

<figure data-figure="use-previous"></figure>

### Why it never misses

Before each entry, the number we hold is the running value for the position before. That is true at the start, where it is 0. One step of the rule turns it into the running value for this position, so it stays true to the end. Every position is therefore checked once, with the right number, and in order.

A running value above `k` stays out of the answer, but the next step still needs it. In the example, 5 is left out, and the last total is 5 × 4 + 1 = 21.

### Where near misses go wrong

One version compares `total` with `k`, before taking the remainder. The picture below runs it on the same example.

<figure data-figure="compared-too-early"></figure>

It can go wrong once a total reaches `m`. The test `modulo-trap` catches it too: a total of 9 leaves 4, which is exactly `k`.

Another version uses `<` in place of `<=`. A running value equal to `k` belongs in the answer, and the test `equal-threshold` catches this.

A third problem is size. A total can pass 10 billion, which doesn't fit in 32 bits. In C++ and Java, use a 64-bit integer for it. The test `value-limits-small` catches this.

### Cost

Each entry takes one multiplication, one addition, one remainder and one comparison. The time is O(n). Beyond the answer we keep only the running value and the total, so the extra space is O(1).
