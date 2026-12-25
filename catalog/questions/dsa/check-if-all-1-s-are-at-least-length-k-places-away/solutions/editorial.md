## Compare every pair of 1s

Two neighbouring 1s too close together make the answer `false`, and the array can hold many 1s. Which pairs of 1s must we measure?

Take two 1s at positions `p` and `q`, with `p` first. The number of boxes between them is `q - p - 1`. Call that their **gap**. When the two are neighbours, no other 1 lies between them, so every box in the gap is a zero.

The simplest way measures every pair. List the positions of the 1s, work out each pair's gap, and return `false` if one is less than `k`.

The picture below does this on the first example, `nums = [1, 0, 0, 1, 0, 0, 0, 1]` with `k = 2`. Watch the second step, where the two 1s are not neighbours.

<figure data-figure="every-pair"></figure>

The question asks only about neighbours, so why is it safe to check the wider pairs too? A wider pair's gap holds a neighbouring pair's gap whole. It is never shorter, so it never fails unless a neighbouring pair fails as well.

The cost is the trouble. With `m` 1s there are about m² / 2 pairs, so the time is O(m²). An array of 100,000 boxes with 18,000 1s has over 160 million pairs. The list of positions takes O(m) space.

## Check each 1 as you reach it

Turn that last fact around. If the wider pairs can never be the shortest, we don't need to measure them at all. Only neighbours matter, and each 1 has just one neighbour before it: the last 1.

So walk the array once and keep one position, `last`. At each 1:

1. If there is a last 1, work out the gap, `i - last - 1`. If it is less than `k`, return `false`.
2. Set `last` to `i`.

If the walk ends, return `true`. The picture below runs this on the same array. Watch the pair 0 and 7: it is crossed out without being measured.

<figure data-figure="walk"></figure>

The next picture runs the same code on the second example, `nums = [0, 1, 0, 1, 0]` with `k = 2`. It starts with a zero, and it has a short gap.

<figure data-figure="short-gap"></figure>

### Why nothing is missed

Every neighbouring pair has a later 1. When the walk reaches it, `last` holds the earlier one, because no 1 came between. So every neighbouring gap is measured once.

An array with no 1s, or just one, never has a gap to check and returns `true`. When `k` is 0, even two touching 1s pass, since their gap is 0.

### Two near-misses

**Comparing `i - last` with `k`.** The difference of two positions is one more than the gap. On the second example it lets a gap of 1 pass when `k` is 2.

<figure data-figure="off-by-one"></figure>

**Counting all the zeros together.** A total can't say where the zeros are. On `nums = [1, 0, 0, 0, 1, 0, 1]` with `k = 2`, a wide gap hides a short one.

<figure data-figure="totals"></figure>

### Cost

Each box is read at most once, with a fixed amount of work, so the time is O(n). We keep one position, so the space is O(1).
