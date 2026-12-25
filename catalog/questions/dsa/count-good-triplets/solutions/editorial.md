## Check every triple in order

A triple is good only when three separate gaps pass. It is easy to check two and forget the third.

The list is short, though. Even 100 values make only 161,700 triples, and each one takes a few subtractions. So we can try them all.

Pick the positions in order: `i`, then `j` after it, then `k` after that. The gap between the first two values doesn't depend on `k`. So check it as soon as `j` is chosen. If it is over `a`, every triple starting with that pair fails, and we can skip them all at once.

The picture below runs this on `arr = [18, 14, 11, 15]` with `a = 4`, `b = 3` and `c = 5`. Each row of the grid of triples is a first pair, and each column a third value. Watch the pair 18 and 11: one failed gap crosses out the rest of its row, and no third value is tried.

<figure data-figure="every-triple"></figure>

These four triples end in four different ways. Only 18, 14, 15 is good. Each of the others fails on a different limit.

### Why the count is exact

Because `i < j < k`, each set of three positions comes up exactly once. It is counted only after all three gaps pass. The early skip drops only triples whose first gap has already failed, so it never loses a good one.

### Two ways to miscount

**Forgetting the outer gap.** Two small gaps can add up to a large one. In the test `outer-pair-too-far`, the values are 1, 5 and 9. Both inner gaps are 4 and pass, but 1 and 9 are 8 apart and `c` is 0. The answer is 0, and a check of only two gaps returns 1.

**Using `<` in place of `<=`.** A gap equal to its limit is allowed. In the picture, 18 and 14 are exactly 4 apart and `a` is 4. The test `exact-limits` has all three gaps on their limits, so its answer is 1. Strict checks return 0.

### Cost

There are three loops, one inside another, over at most `n` positions each. That is O(n³) time. The skip saves work on many lists, but not when `a` is large enough for every pair to pass. Only the count and a few numbers are stored, so the space is O(1).

Cubic time is fine here because `n` is at most 100. With 5,000 values there would be about 21 billion triples, and we would need a faster way.
