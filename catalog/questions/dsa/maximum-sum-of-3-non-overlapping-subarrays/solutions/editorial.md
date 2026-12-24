## Try every triple of windows

The largest window isn't always part of the answer. It can block two others that together are worth more. So the three windows have to be judged by their total, not one at a time.

The simplest way is to try them all. First work out the sum of each window, named by its start. Then try every first start `a`, every middle start `b` at least `k` after it, and every last start `c` at least `k` after that. The gaps of `k` keep the windows from sharing a position.

The picture below walks the fourth example. Each blank cell is one choice of three starts, and each step adds up one of them.

<figure data-figure="every-choice"></figure>

It is correct, because no choice is skipped. The starts are tried in dictionary order, so on a tie the choice already held is the right one to keep.

But a long list has far too many choices. With 20,000 numbers and `k = 1` there are more than a trillion. That is O(n³) time, and O(n) space for the sums.

## Best window on each side of every middle window

Look at what the loops repeat. While the middle window stays put, brute force pairs every first window with every last one. But a window left of the middle and a window right of it can never overlap. So the two sides are separate choices, and each side just wants its largest sum.

The picture below fixes one middle window at a time. Watch the grids: one cell gets added up, and the rest are crossed out.

<figure data-figure="fixed-middle"></figure>

### Preparing the answers

Two things must be quick: the sum of a window, and the best window on each side.

For the sums, keep running totals of the list, called prefix sums. A window's sum is the total up to its end minus the total before its start.

<figure data-figure="window-sums"></figure>

For the left side, walk the window sums once from the left and carry the best start along. `left[i]` is the start of the best window at or before `i`.

<figure data-figure="from-the-left"></figure>

For the right side, make the same walk from the right end. `right[i]` is the start of the best window at or after `i`. Watch what a tie does this time.

<figure data-figure="from-the-right"></figure>

Now every middle start `b` needs two looks: `left[b - k]` and `right[b + k]`. The picture below puts it together.

<figure data-figure="two-looks"></figure>

### Why it is correct

Every allowed choice has some middle window, and we try them all. For each one, no other left or right window gives a larger total.

Ties need the same care on both sides: always keep the earlier start. From the left, that means moving only when a window is strictly larger. From the right, it means moving on a tie too, because the new window is the earlier one. Using `>` in both passes returns `[0, 3, 6]` instead of `[0, 3, 5]` on `nums = [1, 2, 1, 5, 2, 2, 4, 2]` with `k = 2`.

The last loop moves only on a strictly larger total. A later middle never has an earlier first window, so the first choice found also comes first in dictionary order.

### Cost

The running totals, the window sums, the two passes and the final loop each go through the list once. That is O(n) time. The totals, the sums and the two rows of best starts take O(n) space.
