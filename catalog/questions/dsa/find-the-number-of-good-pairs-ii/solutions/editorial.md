## Check every pair

Each number of `nums2` may divide many numbers of `nums1`, and we don't know which.

The simplest way is to try them all. Multiply a number of `nums2` by `k` and call the result its target. The pair is good when the target divides the `nums1` number with nothing left over.

The picture below runs this on the second example, where `k` is 3. The grid has a cell for every pair, and each step settles one.

<figure data-figure="every-pair"></figure>

It is correct, because no pair is skipped. But two lists of 100,000 numbers make 10 billion pairs. That is O(n × m) time and O(1) space, which is too slow.

Don't leave out `k`. On `nums1 = [8, 12, 16, 24]`, `nums2 = [2, 3]` and `k = 4`, dividing by 2 and 3 alone gives 6. It wrongly counts 12 with 2, but the target there is 8, and 8 does not divide 12. The answer is 5.

## Tally the first list, then answer each target once

Most of those divisions fail, and we can tell in advance which ones won't. A target `t` divides only `t`, `2t`, `3t` and so on. So go straight to those values and see how many positions of `nums1` hold them.

For that we need a tally: an array with one slot for each value, up to the largest in `nums1`. Slot `v` says how many positions of `nums1` hold the value `v`.

The picture below fills the tally first. Then watch the orange slots: each target starts at its own slot and jumps by its own size.

<figure data-figure="tally-slots"></figure>

Two kinds of target need no jumps:

- **A target seen before.** It has the same answer, so we keep each answer and look it up.
- **A target above the largest value.** It divides nothing in `nums1`, so it adds 0 and we skip it.

### Why it is correct

The slots a target visits are exactly the values it divides. Every other value, below `t` or between two of them, leaves a remainder. So skipping its slot loses nothing.

Each slot holds a number of positions, not a yes or no. On `nums1 = [4, 4, 4]`, `nums2 = [2]` and `k = 1`, slot 4 holds 3, and the answer is 3. Turning `nums1` into a set would give 1.

### Cost

Let `V` be the largest value in `nums1`. A target `t` visits about `V / t` slots, and each different target does so once. Even if every value from 1 to `V` were a target, the visits would be `V/1 + V/2 + V/3 + ...`, which adds up to about `V log V`. For a `V` of 1,000,000 that is never more than about 14 million visits, against 10 billion divisions.

Filling the tally and looking up the answers takes one pass over each list. So the time is O(n + m + V log V), and the space is O(V) for the tally and the kept answers.

The total can reach 10 billion, when every number in both lists is 1 and `k` is 1. Use a 64-bit integer for it in C++ and Java.
