## Sort both sides at every cut

We want a low left sum and a high right sum. But the two halves share one list. A value removed from one place shifts which half the others fall in.

So fix one thing first: where the left half ends. Put a cut between the two halves. The left half comes from before the cut, and the right half from after it.

Now the halves stop affecting each other. The left side takes its `n` smallest values, and the right side takes its `n` largest. Everything else is removed, which is always exactly `n` values.

Each side needs at least `n` values, so the cut comes after `n` of them at the earliest, and after `2n` at the latest.

The picture below tries every cut on the fourth example. Watch which values each side takes as the cut moves.

<figure data-figure="every-cut"></figure>

This is correct. Any choice of `2n` values has a cut between its halves, and at that cut no choice beats the smallest and the largest. The order inside a half doesn't matter, because we only add.

But there are `n + 1` cuts, and each one sorts the whole list again. That is O(n² log n) time and O(n) space, too slow for 300,000 values.

## Sweep from both ends with two heaps

Moving the cut one place changes very little. One value joins the left side, so its `n` smallest change by at most one. The new value comes in, and the largest of the `n + 1` goes out.

A value that goes out never returns. There are `n` values no larger than it before the cut, and they stay there at every later cut.

So we need a store that gives up its largest value quickly. That is a max-heap: it keeps the largest item in front, and adding or removing one takes O(log n). The Python and JavaScript code only has a min-heap, which keeps the smallest in front, so it stores negated values.

The picture below works out all the left sums in one pass. Watch what joins and what leaves.

<figure data-figure="left-sums"></figure>

The right sums work the same way from the other end. The cut moves left, and each step adds one value and drops the smallest. This time the store is a min-heap.

<figure data-figure="right-sums"></figure>

Notice that 17 is held in both passes. That is fine, because the passes are separate. Any one cut puts 17 on one side only.

Now every cut has its two sums. One last pass subtracts them.

<figure data-figure="subtract"></figure>

### Why nothing is missed

The two rows hold the same sums that sorting found, for the same cuts. Only the way we reach them changed.

The last cut is easy to lose. The cuts run from `n` to `2n`, both included. On `nums = [5, 6, 1, 2, 9, 10]`, stopping one early gives -13. The last cut keeps 1 and 2 on the left and 9 and 10 on the right, for -16.

The sums need 64 bits. A half can hold 100,000 values of 100,000 each, which adds to 10 billion.

### Cost

Each of the two passes moves `n` values through a heap of about `n` items, at O(log n) each. That is O(n log n) time. The heaps and the two lists of sums take O(n) space.
