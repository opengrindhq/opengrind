## Scan each window

When the window slides, one number leaves and one comes in. If the largest is the one that leaves, which number takes its place?

The simplest way is not to remember anything. Look at all `k` numbers of each window and keep the largest.

The picture below does this on the fourth example, with `k = 3`. Each row of the grid is one window. Watch the grey cells: the row above has just read them.

<figure data-figure="every-window"></figure>

It is correct, because every window is checked in full. But 100,000 numbers with a window of 50,000 make about 2.5 billion reads. That is O(n × k) time and O(1) extra space. We need to remember something from one window to the next.

## Keep a heap of candidates

Remembering only the largest is not enough, because it leaves. So put every number in a max-heap, a structure that always has its largest item on top. Store each number's position with it.

The top may be a number that has left the window. So before reading it, check its position, and throw it away if it is outside. An old number deeper in the heap does no harm, because only the top is read.

<figure data-figure="heap"></figure>

Each number goes into the heap once and comes out at most once. Each move costs O(log n), so this is O(n log n) time and O(n) space.

Look at the last step again. The heap still holds the 4, the 5, the 2 and the 1. Each was followed by a bigger number. Can any of them still win? If not, why keep them?

## Keep a monotonic deque of indices

**A number can never win again once a later number is at least as big.** The later one leaves the window last. So every window still to come that holds the old number holds the bigger one too.

So drop those beaten numbers the moment they are beaten. The ones still waiting then go down in value from left to right. The front is always the largest, and when it leaves, the next in line is ready.

We add and drop at the back, and let the front go. A list open at both ends is a deque. One kept in falling order is called a monotonic deque. It holds positions, not values, so we can tell when the front has left.

The picture below runs it on the same numbers. Watch the 5: it waits behind the 9, then takes over with no scan. Then watch the first 6 clear out everything smaller.

<figure data-figure="deque"></figure>

### Why nothing is missed

A number is dropped for one of two reasons. It has left the window, or a later number is at least as big. Neither kind can be needed again, so the largest is always still waiting. It is at the front, because every number behind it is smaller.

The front must go by its position. On `nums = [5, 1, 1, 1]` with `k = 2`, the 1s never beat the 5. Without the position check, the 5 is reported for all three windows, but the answer is `[5, 1, 1]`.

The check must not be a step late either. With `k = 1`, each window holds only the newest number. On `[3, -2, 8, 5]`, a front that stays one step too long gives 3 for the second window instead of -2.

### Cost

One arrival may drop many numbers. But each number goes in once and comes out at most once, so all the drops together are at most `n`. That is O(n) time, however wide the window. The deque holds at most `k` positions, so it takes O(k) space.
