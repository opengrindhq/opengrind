## Sorted split DP

The photos can be grouped in a huge number of ways, and every group depends on what the others took. We need a reason to look at only a few of those ways.

Sorting gives one. Suppose two groups overlap when their photos are laid out in order. Pool the photos of both. Give the smallest ones to the group that had the smallest photo, and the rest to the other, keeping both sizes. The picture below does this with four photos of the first example.

<figure data-figure="untangle"></figure>

The larger of the two errors never grows. The group with the smallest photo keeps it and takes the next smallest ones, so its top can only come down. The other group takes the largest photos, so its bottom can only go up. Its top may go up too. But then the largest photo was in the same group as the smallest, and that group's error was already at least as large.

So some best split takes its groups as runs of neighbours in sorted order.

Now only the cuts are left to choose. Look at the last group. If we know where it starts, two numbers decide the split's error. One is the best error of the photos before that start. The other is the last group's own error. The larger of the two counts.

The picture below works this out for the first example, one photo at a time. Watch the second row: each answer it gains is used by later steps.

<figure data-figure="last-group"></figure>

Building each answer from the answers to shorter lists is called dynamic programming, or DP. It is correct, because every allowed start of the last group is tried.

But each photo walks back over all the starts before it. For 10,000 photos that can be about 50 million starts. That is O(n²) time, with O(n) space for the rows.

## Binary search on the error with a DP

Finding the best error is hard. Checking one is easier. Pick a limit, and ask whether the photos can be split with no group's error over it.

The obvious check fills each group as far as the limit allows, then opens the next. The picture below tries that on the first example.

<figure data-figure="fill-up"></figure>

At limit 4 it leaves the 12 alone and says no, though a split exists. Closing every group at exactly `k` photos fails too. In `fixed-blocks-trap`, the photos 1, 2, 3, 10, 11, 12 with `k = 2` would put 3 with 10. Neither rule is safe, so the check has to remember every place where a group can start.

That takes one 1 or 0 for each place. A place gets 1 if the photos before it can be split within the limit. A group ending at some photo has a stretch of possible starts:

- It can't start too far back, or its error passes the limit.
- It can't start too late, or it has fewer than `k` photos.

If that stretch holds any 1, the next place gets 1 too.

Scanning the stretch each time would be slow again. So keep a running count of the 1s, called prefix counts. The count just past the stretch, minus the count at its first place, is the number of 1s inside. The picture below checks limit 2 and then limit 1 on the fourth example. The two grey cells are the counts being subtracted.

<figure data-figure="reach-back"></figure>

Both ends of the stretch only ever move right, because the photos are sorted. So one check is a single walk.

Now find the smallest limit that works. A split that fits one limit fits every larger limit too. So the limits divide once: those that fail, then those that work. One check in the middle settles a whole side. This is binary search on the answer.

<figure data-figure="halve-limits"></figure>

### Why nothing is missed

A limit is dropped for one of two reasons: it fails, or a smaller limit also works. The answer is neither, so it is never dropped. The largest limit always works, because one group can hold every photo.

### A trap

The latest start is `i - k`, not `i - 1`. With `i - 1`, a group of one photo is allowed, and every error drops to 0. The second example shows it: the answer is 15, and that mistake returns 0.

### Cost

Sorting takes O(n log n). Each check walks the photos once, and halving a range of up to a billion takes about 30 checks. In all that is O(n log n + n log(max − min)) time. The 1s and their counts take O(n) space.
