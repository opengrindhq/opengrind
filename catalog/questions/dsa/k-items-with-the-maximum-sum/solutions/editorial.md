## Pick one item at a time

We must pick exactly `k` items, even when the good ones run out. So some picks may have to lower the sum, and we want as few of those as possible.

We could try every mix of 1s, 0s and -1s that makes `k` items. But each pick uses up one of the `k` places, whatever its number is. So every place should hold the largest number still in the bag.

That gives a simple loop. Pick a 1 while there is one. When the 1s are gone, pick a 0. When both are gone, pick a -1. The picture below does this on the first example. Watch the sum under each pick: it climbs, stays flat, then falls.

<figure data-figure="one-at-a-time"></figure>

### Why nothing beats it

Compare the picks with what is still in the bag. Nothing left is larger than anything picked. Swapping a picked item for a left one can't raise the sum, and neither can swapping several. So no other `k` items do better.

Taking the best item left at each step is called a greedy algorithm. It is safe here because a pick never changes what the other items are worth.

### Cost

The loop makes `k` picks, and each takes constant work. That is O(k) time. It keeps three counts and a sum, so O(1) space.

## Take in order

The loop always empties the bag in the same order: 1s, then 0s, then -1s. So we don't need to make the picks. We can count how many land in each group.

- **The 1s taken** are `min(k, num_ones)`. We take them all, or only `k` of them when there are more than we need.
- **The -1s taken** are whatever the 1s and 0s can't cover: `k - num_ones - num_zeros`. When that is negative, the 1s and 0s were enough, so the count is 0.

The 0s add nothing, so they need no term of their own in the sum. They still matter, because each one fills a place that would otherwise need a -1. The answer is the 1s taken minus the -1s taken. The picture below lays the same bag out in order and counts the seven picks.

<figure data-figure="take-in-order"></figure>

### Two easy mistakes

Leaving out the 0s makes the -1s start too early. With one 1, three 0s, two -1s and `k = 3`, that gives -1. The right answer is 1, from the 1 and two 0s.

Forgetting `max(0, ...)` breaks the same bag. There, `k - num_ones - num_zeros` is `3 - 1 - 3 = -1`. Subtracting it adds 1 to the sum, and the code returns 2 from a bag with a single 1.

### Cost

There are a few additions and comparisons, however large the counts are. That is O(1) time and O(1) space.
