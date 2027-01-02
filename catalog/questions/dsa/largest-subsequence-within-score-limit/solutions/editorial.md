## Try every length

You can't give a position a cost until you know how many positions you will choose. Choose one more, and every cost changes. So picking positions one at a time keeps going wrong.

Fix the length first. Say we choose exactly two positions. Now each position has one cost: two times its position, plus its value. That cost doesn't depend on which other position we pick.

So the lowest score for a length `k` is the sum of the `k` lowest costs. The picture below does this for the fourth example. Watch the two smallest values: they are not the two lowest costs.

<figure data-figure="one-length"></figure>

We want the largest length whose lowest score is within the limit. Try the lengths from the longest down, and stop at the first one that fits. The picture below fills one line of costs for each length.

<figure data-figure="every-length"></figure>

Look at positions 1, 2 and 4 in that grid. At length 3, position 4 is one of the three cheapest. At length 2 it isn't. The best choice for one length can't be reused for the next, so each length is worked out again from `values`.

This is correct, because every longer length was tried first. But each length sorts all `n` costs, and there can be `n` lengths. That is O(n² log n) time and O(n) space. With 100,000 positions it is far too slow.

## Binary search on the length

Most of those totals tell us something we could have known. To see why, take the cheapest choice for some length and drop one position. One cost leaves the sum, and each cost left is multiplied by one less.

<figure data-figure="drop-one"></figure>

So the lowest score always falls when the length falls. If a length fits, every shorter one fits. If a length is over the limit, every longer one is over too. The lengths split once, and one total tells us which side of the split it is on.

Keep two lengths, `lo` and `hi`, with the answer always between them. Start `lo` at 0, since choosing nothing always fits. Start `hi` at `n`. Then work out the lowest score at the middle length, `mid`.

- If it fits, no shorter length is the largest. Move `lo` onto `mid`, which may be the answer.
- If it is over, so is every longer length. Move `hi` to `mid - 1`.

Stop when `lo` and `hi` meet. The picture below runs this on the same values. Watch which lines of the grid stay blank.

<figure data-figure="halve-lengths"></figure>

Halving a range of possible answers like this is called binary search on the answer.

### Why nothing is missed

A length is crossed out for one of two reasons. It is over the limit, or a longer length also fits. The largest length that fits is neither, so it always stays.

`mid` is rounded up, so it is always above `lo`. Rounded down, it would equal `lo` when two lengths are left. Moving `lo` onto it would change nothing, and the loop would never end.

### When no length fits

On `values = [7, 9]` with a limit of 5, the cheapest position costs 8 at length 1. Length 1 is tried and fails, so `hi` moves to 0 and the answer is 0.

Starting `lo` at 1 would return 1 here without ever testing it. Starting at 0 needs no extra check.

### Cost

Each total sorts `n` costs, which takes O(n log n). The range of lengths halves each time, so there are about log n totals: 17 for 100,000 positions. That is O(n log² n) time. The costs take O(n) space.

In C++ and Java, work in 64 bits. At length 50,000, the last of 100,000 positions alone costs 5 billion, and a 32-bit integer stops near 2 billion.
