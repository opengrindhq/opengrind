## Sort by distance

The values nearest to `x` can lie on both sides of it, and we don't know how many to take from each side.

The simplest way is to ask each value how far it is from `x`. Sort by that distance, with the smaller value first on a tie. Keep the first `k`, then put them back in ascending order.

The picture below does this for the fourth example, with `k = 3` and `x = 10`. Watch where the kept values sit in the list.

<figure data-figure="by-distance"></figure>

This is correct. It takes O(n log n) time and O(n) space. But it sorts a list that was sorted already, so it misses something.

The kept values are side by side, and that is no accident. The list climbs, so walking away from `x` in either direction only takes you farther. So there is always an answer that is one block of `k` neighbours.

## Drop the farther end

Look at the two ends of the list. Every other value lies between them, so none is farther from `x` than both ends are. The farthest value is always at an end.

So drop whichever end is farther, and repeat until `k` values are left. When both ends are equally far, drop the larger value, because the smaller one counts as nearer.

<figure data-figure="drop-ends"></figure>

Each pass removes one value, and only when at least `k` others are at least as good. So nothing we need is ever lost. Moving two ends toward each other like this is called two pointers.

There are `n - k` passes, so this is O(n) time. The two positions take O(1) space beyond the answer.

## Binary search for the block's start

The answer is one block, so all we need is where it starts. A block of `k` can start anywhere from 0 to `n - k`. Can one look rule out many of those starts?

Take the block that starts at `mid`. Compare its first value, `arr[mid]`, with the value just after it, `arr[mid + k]`. Moving the block one place right trades the first for the second.

- **The first value is farther from `x`.** The trade is good, so the answer starts after `mid`. Every block that starts at `mid` or before misses the nearer value.
- **The first value is nearer, or they tie.** The trade is no better, so the answer starts at `mid` or before. Every later block misses `arr[mid]` and holds a value at least as high as `arr[mid + k]`.

Each look cuts the possible starts in half. Halving a range like this is binary search. In the picture below, each row of the grid is one possible block. Watch how many rows each comparison crosses out.

<figure data-figure="halve"></figure>

Dropping ends took five passes on this list. Here three comparisons are enough.

### Two traps at the edges

**A tie must not move right.** In the last step, 6 and 14 are both 4 away. Moving right would trade 6 for 14, but the smaller value must win.

**`hi` moves onto `mid`, not one before it.** The block at `mid` may be the answer itself.

### Where distances alone fall short: repeats

The argument above needs `arr[mid]` and `arr[mid + k]` to be different values. When they are equal, their distances are equal too, and the tie sends the search left. If `x` is larger than both, that is the wrong way.

Take `arr = [-4, -4, -4, 4]`, `k = 1` and `x = 3`. The nearest value is 4. The first comparison is -4 against -4, so the search moves left and returns -4.

Leaving out the absolute values repairs it. Compare `x - arr[mid]` with `arr[mid + k] - x`. When both values are the same and below `x`, the first is positive and the second negative, so the search moves right. For every other pair the choice is the same as before.

### Cost

There are `n - k + 1` possible starts, and each comparison halves them. That is O(log(n - k)) comparisons, at most 14 for 10,000 values. Copying the answer out takes O(k). Beyond the answer, the space is O(1).
