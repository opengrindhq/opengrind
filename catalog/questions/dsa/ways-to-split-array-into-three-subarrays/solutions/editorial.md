## Try every pair of cuts

A split needs two cuts, and moving either one changes two sums at once. We don't know which pairs of cuts work.

The simplest way is to try them all. Call a cut 3 when three numbers stand before it. The first cut `a` ends the left piece, and the second cut `b` ends the middle one.

Adding up three pieces for every pair would be slow. So first store running totals: `prefix[k]` is the sum of the first `k` numbers. Then the left piece is `prefix[a]`, the middle is `prefix[b] - prefix[a]`, and the right is `total - prefix[b]`.

The picture below weighs every pair for `nums = [2, 1, 1, 2, 6, 4]`. Watch each row of the grid from left to right: too light, then good, then too heavy, though a row can skip a stage.

<figure data-figure="every-split"></figure>

It is correct, because no pair is skipped. But 100,000 numbers make about 5 billion pairs. That is O(n²) time, with O(n) space for the running totals.

## Search for the two ends of the good cuts

No number is negative. So as the second cut moves right, the middle piece never shrinks and the right piece never grows. Once the middle is big enough it stays big enough, and once it is too heavy it stays too heavy. **For one first cut, the good second cuts sit side by side, so we need only the two ends of that run.**

Say the left piece sums to `left`. Each rule becomes a limit on the running total at the second cut:

- The middle must hold at least `left`. So the total there is at least `least = left + left`.
- The middle and right pieces share `total - left`. The middle may take at most half of it, rounded down. So the total is at most `most = left + half`.

The running totals are in order already. A binary search finds `low`, the first cut whose total reaches `least`. Another finds `high`, the last cut whose total stays within `most`. Then `high - low + 1` second cuts are good.

In the picture below, each step fills a whole row of the grid from two searches.

<figure data-figure="two-ends"></figure>

For the first cut at 3, `low` is 5 and `high` is 4. No total lies between the limits, so that row adds nothing. The code must check for this. On `nums = [3, 1, 1]` the ends cross so far that adding the size would take 1 away from the count.

### Zeros need two more limits

The sum rules alone don't keep the pieces non-empty. If the left piece sums to 0, even an empty middle is heavy enough. So `low` is at least `a + 1`, and `high` is at most `n - 1`. The picture below shows why.

<figure data-figure="all-zeros"></figure>

### Why it is correct

Every cut before `low` makes the middle too light or empty. Every cut after `high` makes it too heavy or leaves the right piece empty. The cuts from `low` to `high` pass both rules. Each split has one first cut, so it is counted once.

Equal sums are good, so both searches include ties. On `nums = [1, 1, 2]` strict comparisons return 0, but the answer is 1.

### Cost

There are `n - 2` first cuts, and each needs two searches of O(log n) steps. That is O(n log n) time, and the running totals take O(n) space.

The searches can go too. As the first cut moves right, `low` and `high` never move left. Two markers that only walk forward find them all in O(n) time.
