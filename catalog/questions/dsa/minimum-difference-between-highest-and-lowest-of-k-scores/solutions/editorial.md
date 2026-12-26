## Sort, then compare each block of k

You may choose any `k` scores, from anywhere in the list. Call the chosen scores a group. Its spread is its highest score minus its lowest. We want the smallest spread.

The simplest method tries every group and measures each one. That is far too many. With 1,000 scores and `k = 10` there are more than 10^23 groups.

Most of those groups can't win. Only the lowest and highest scores of a group count. So fix the lowest score, and ask how low the highest can be. The best choice is the `k - 1` scores that come next in sorted order. Any other choice leaves one of them out and has to reach further up.

The picture below shows this on the second example, with `k = 3`. It draws all ten groups, gathered by lowest score. Watch the grey rows: each one starts where a blue row starts, and ends further right.

<figure data-figure="groups"></figure>

So one group is enough for each lowest score. In sorted order it is always `k` neighbours, which we call a block. Sort the scores, measure every block, and keep the smallest spread. The spread is one subtraction, the block's last score minus its first.

The next picture runs the code on the same five scores. Watch the bracket: it moves one place at a time and always covers `k` scores.

<figure data-figure="blocks"></figure>

Moving a block of fixed size along a list like this is called a **sliding window**.

### Why it's correct

Take any group and look at its lowest score. The block that starts there has the same lowest score. Its other scores are the nearest ones above, so its highest is no higher than the group's highest. So the block's spread is no larger. Every group is matched or beaten by some block, and we measure every block.

Equal scores change nothing. They stand side by side after sorting, and a block of equal scores has spread 0. When `k` is 1, the highest and lowest are the same score, so the answer is 0. When `k` is the length of the list, there is only one block.

### The traps

**Forgetting to sort.** The closest scores can stand far apart in the order given. The picture below shows this on `unsorted-window-trap`, where the right answer is 2.

<figure data-figure="as-given"></figure>

**Taking the smallest gap.** The gap between two neighbours is the spread only when `k` is 2. In `k-greater-than-two-trap`, `k` is 3, so the block's first and last scores decide.

<figure data-figure="gap"></figure>

**Stopping one block early.** The last block starts at position `n - k`, for `n` scores. In `last-window-best` that block holds 100 and 101, and it is the best one.

### Cost

Sorting takes O(n log n) time. After it, there are at most `n` blocks and each needs one subtraction, which is O(n). So the total is O(n log n) time. The pass keeps only a few numbers, so it needs O(1) extra space. The sort works on the list itself, though some languages use extra memory while sorting.
