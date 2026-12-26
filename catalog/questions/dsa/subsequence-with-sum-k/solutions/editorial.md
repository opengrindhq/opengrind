## Try every group of numbers

One number never tells you whether to keep it. It may finish one group and spoil another.

So try every group. Each number is either kept or skipped. Add up each group, and return `true` as soon as one makes `k`. If none does, return `false`.

The picture below does this for `[5, 6, 9]` with `k = 10`. Each column is one group.

<figure data-figure="every-group"></figure>

Nothing is missed, but every extra number doubles the work. With `n` numbers there are 2^n groups, and adding one up takes up to `n` steps. That is O(2^n · n) time and O(1) space. At 20 numbers it is about 21 million steps, which takes Python more than a second.

## Take in one number at a time

In the first example, `[2, 3, 7, 8]` with `k = 11`, both 2 + 8 and 3 + 7 make 10. If another number came next, it wouldn't matter which group made the 10. Only the sum matters.

So keep the sums, not the groups. There can be a million groups, but no more than 2,000 sums from 1 to `k`.

Go through the numbers once. For each sum, keep a mark that says whether some group of the numbers so far makes it. A new number `x` gives every group two choices:

- Skip `x`, and the sum stays where it is.
- Keep `x`, and the sum moves right by `x`.

The picture below builds one row of marks for each number, for `[4, 3, 3]` with `k = 6`. Watch the last step: one arrow lands on 6, and the other on a sum that is already marked.

<figure data-figure="rows"></figure>

This is called subset sum, a kind of dynamic programming: each row is worked out from the one before.

### One row is enough

Each row reads only the row above it. So we can keep a single row, `reachable`, and update it in place. Sum `s` gets a mark when `s - x` has one.

Now the order matters. The picture below visits the boxes from `k` down, for `[2, 5, 1]` with `k = 4`.

<figure data-figure="down"></figure>

We move leftwards, and the box we read is further left still. So this number hasn't touched it yet. Its mark can only come from earlier numbers.

Go from left to right and that breaks. The next picture shows it on the same list.

<figure data-figure="up"></figure>

### Why it's correct

Every group of the numbers so far either skips the newest number or keeps it. If it skips it, its sum already has a mark. If it keeps it, the rest of the group made `s - x` earlier, so that box has one. No sum is missed, and no mark is made without a real group behind it.

Box 0 starts with a mark, for keeping nothing. It lets a number be a group on its own, as in `[5]` with `k = 5`. The empty group is never the answer, because `k` is at least 1.

### Why not take the biggest number that fits?

It looks at each number once, but one early choice can block the right group. The picture below runs it on `[4, 3, 3]` again.

<figure data-figure="biggest-first"></figure>

### Cost

Each of the `n` numbers visits at most `k` boxes, so the time is O(n · k). At the limits that is 20 × 2,000, or at most 40,000 steps instead of 21 million. The row has `k + 1` boxes, so the space is O(k).
