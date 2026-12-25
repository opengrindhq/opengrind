## Two counts per index

The hard part is that a swap can look needless now and save swaps later.

The picture below shows a shortcut going wrong. It swaps an index only when a number there is out of order. Watch index 1, where nothing looks wrong yet.

<figure data-figure="only-when-forced"></figure>

So the first bad number doesn't tell us which index to swap. The simple fix is to try everything: keep or swap each index, and check both lists. That is correct, but `n` indices have 2ⁿ combinations. It is far too slow for 100,000 indices.

### What the next index needs to know

Look at two neighbouring indices. There are only two ways their numbers can line up:

- **Straight across.** `nums1[i-1] < nums1[i]` and `nums2[i-1] < nums2[i]`. The two indices may make the same choice: both kept or both swapped.
- **Crossing over.** `nums1[i-1] < nums2[i]` and `nums2[i-1] < nums1[i]`. The two indices may make opposite choices: one kept, one swapped.

Neither test looks further back than one index. So everything before collapses into two counts:

- `kept`: the fewest swaps up to this index, if this index is kept.
- `swapped`: the fewest swaps up to this index, if this index is swapped.

Index 0 starts them at 0 and 1. Each later index builds its two counts from the two before it. Swapping the index itself adds 1.

Step through the picture on the last example. On top, numbers tinted alike rise from one index to the next. Below, a new count is built from the older box with the same tint.

<figure data-figure="two-counts"></figure>

When both orders rise, each new count may build on either older one. It takes the smaller, tinted purple.

### Why nothing is missed

Take the best set of swaps in which index `i` is kept. Index `i-1` was either kept or swapped, and the two tests cover both cases. The swaps before it must be the fewest for that choice. If fewer would do, we could use those instead, and index `i` would still fit.

Building each answer from smaller, final answers like this is called dynamic programming.

Two mistakes break it:

- **Trying the crossing order only when straight fails.** Both can rise at once, and the crossing one may be cheaper. On `nums1 = [0, 1, 3, 4]` and `nums2 = [0, 2, 2, 3]` that mistake gives 2, but the answer is 1.
- **Replacing a count too early.** Both new counts read the old ones, so work out both before you store either.

### Cost

Each index takes two tests and a few comparisons, so the time is O(n). Only the last two counts are stored, so the space is O(1).
