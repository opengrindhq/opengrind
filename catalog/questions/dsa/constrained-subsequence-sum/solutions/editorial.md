## Scan the window each step

Let `best[i]` be the largest sum of a valid subsequence whose last pick is position `i`. That subsequence either starts at `i`, or continues from some earlier pick `j` with `i - k <= j < i`. So `best[i] = nums[i] + max(0, best[j])` over those `j`, where the `0` covers starting fresh.

Scanning the window for each `i` is correct. It takes O(n × k) time and O(n) space.

## Keep the window's sums in a heap

A max-heap of `(best sum, position)` gives the best sum in reach at the top. Positions that have left the window are removed only when they reach the top. That gives O(n log n) time and O(n) space.

## Monotonic deque

Keep a deque of positions whose best sums decrease from front to back. The front is the best pick still in reach. Each step does three things:

1. Drop positions from the front that are more than `k` behind `i`.
2. Read the front as the best extension, taking `0` if it is negative or the deque is empty.
3. Pop positions from the back whose sums are no larger than `best[i]`, then push `i`.

A popped position can never be the best extension again, because `i` is newer and stays in reach at least as long. Each position is pushed and popped at most once. The answer is the largest `best[i]`.

Take `nums = [3, -5, 4, -2, 6]` with `k = 2`. The best sums are `3, -2, 7, 5, 13`. Position 1 carries 3 from position 0, giving -2. Position 2 pops positions 0 and 1 (sums 3 and -2) from the back of the deque, because 7 beats both. Position 4 carries 7 from position 2, giving 13. The answer is 13.

The deque version runs in O(n) time and O(n) space.
