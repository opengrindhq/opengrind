## Sort each window

A median depends on the order of every number in the window, and the window keeps changing.

The simplest way is to copy each window, sort the copy, and read the middle. With an odd `k` that is one number. With an even `k` it is the average of the two in the middle.

The picture below runs this on the fourth example, where `k` is 4. Watch the grey cells: they were in order a moment ago, and we sort them again.

<figure data-figure="every-window"></figure>

It is correct, since the sorted copy is the definition of the median. One slip is common: taking a single middle from an even window. Here is what that returns.

<figure data-figure="one-middle-trap"></figure>

There are about `n` windows, and each sort takes O(k log k) time. The total is O(n k log k). With 100,000 numbers that is far too slow when both the window and the number of windows are large. The copy takes O(k) space.

## Keep the window sorted

When the window moves, one number leaves and one enters. The rest are already in order.

So sort the first window once, then repair it at each move. Binary search finds the number that left, and we take it out. Binary search also finds the place for the new one. The middle is then read directly.

<figure data-figure="keep-sorted"></figure>

If the leaving number appears twice, take out either copy. They are equal, so the list ends up the same.

Finding a place takes O(log k) steps. But every number after it has to shift, up to `k` of them. So the total is O(n k) time, with O(k) space for the list. Shifting a block of memory is quick, so this often passes, but it still slows down as the window grows.

## Two heaps

The median only needs the middle of the window. Cut the sorted window there, into a smaller half and a larger half. The two numbers at the cut are all we ever read, so nothing else has to be in order.

A heap does exactly that. It keeps its largest or smallest number on top, and adds or removes one in logarithmic time. The smaller half, `low`, is a max-heap. The larger half, `high`, is a min-heap.

Two rules hold after every move, counting only numbers inside the window:

1. Nothing in `low` is bigger than anything in `high`.
2. `low` holds half the numbers, rounded up.

A new number goes to `low` if it is not above `low`'s top, and to `high` otherwise. That keeps rule 1. If rule 2 is now broken, one top crosses over. The largest of `low` or the smallest of `high` sits at the cut, so rule 1 still holds.

The hard part is the number that leaves. It may be deep in a heap, where we can't reach it. So we leave it there and only stop counting it. It can do harm only as a top, so we throw it away when it gets there. This is called lazy deletion.

Watch the 4 in the picture below. It leaves the window, turns grey, and stays in `low` until it reaches the top.

<figure data-figure="two-halves"></figure>

### Why it's correct

Before a top is used, any that left the window are thrown away. So both tops are always inside the window. By the two rules, they are the numbers on each side of the cut. With an odd `k`, `low` has the extra number, so its top is the median. With an even `k`, the median is the average of the two tops.

Each entry keeps its position, not only its value. That is how we tell two equal numbers apart when one has left, as in `repeated-values`.

The sizes need the same care. A grey number still takes up room in its heap, so the heap's own size is wrong for rule 2. The code counts the numbers of `low` that are inside the window instead.

Two numbers near the limits don't fit in 32 bits when added. In C++ and Java, add them as 64-bit integers, or `near-the-limits` fails.

### Cost

Each number is added once and thrown away at most once, and each move of the window sends at most one top across. That is a constant number of heap operations per number.

Grey numbers can pile up. When `nums` only rises, the old small ones never reach the top of `low`. So a heap can hold up to `n` entries, and the total is O(n log n) time and O(n) space.
