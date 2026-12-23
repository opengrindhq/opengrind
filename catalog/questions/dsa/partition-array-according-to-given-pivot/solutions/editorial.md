## Three lists joined

Putting the smaller values first is easy. The hard part is keeping each block in the order it had.

The simplest way reads `nums` three times. The first read copies out the smaller values, the second the equal ones, and the third the larger ones. That is correct, and each read keeps the order. But every value is compared three times, when one comparison can tell us its kind.

So read the list once and keep three lists: `smaller`, `equal` and `larger`. Each value goes to the end of the list for its kind. At the end, join the three lists in that order.

The picture below runs this on the first example. Watch each list grow only at its end.

<figure data-figure="three-lists"></figure>

### Why the order holds

Take two values of the same kind. The one that comes first in `nums` is read first, so it joins their list first. Nothing in a list ever moves, so it stays in front. The join puts whole lists one after another, so it changes no order inside them.

Grouping values this way while keeping their order is called a stable partition.

### Equal values need their own list

It is tempting to make only two lists: the smaller values, and everything else. Try `nums = [10, 1, 10, 20, 10, 2]` with `pivot = 10`. The second list becomes `[10, 10, 20, 10]`, and the last 10 sits after the 20. The equal values must come before every larger one, so they need a list of their own.

### Why not swap in place?

Swapping values within `nums` would need no extra lists. It is how quicksort often splits a list around a pivot. But a swap can carry a value past others of its own kind.

The picture below shows it on `nums = [8, 15, 4, 6, 20, 2, 6]` with `pivot = 6`. Watch where the 8 goes in the first step.

<figure data-figure="swap-trap"></figure>

All three blocks are in the right place, but the values inside two of them are not in their first order. That is fine for quicksort, which sorts each block afterwards. Here the order is part of the answer.

### Cost

For `n` values, each one is read once and copied into the answer once. That is O(n) time. The three lists together hold all `n` values, so the extra space is O(n).
