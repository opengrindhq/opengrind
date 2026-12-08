## Sort each window

Copy each window, sort it, and read the middle. For an odd size the median is the middle value. For an even size it is the mean of the two middle values. This is correct and simple, but every window pays for a full sort: O(n k log k) time, O(k) space.

## Keep the window sorted

Keep one sorted copy of the window. Each move takes out the number that left and puts in the one that entered. Both spots are found by binary search, but making room in a list means shifting the numbers after it. That shifting is linear, so the total is O(n k) time, O(k) space.

## Two heaps

Split the window into a smaller half and a larger half. The smaller half sits in a max-heap, the larger half in a min-heap, and their sizes differ by at most one. The median is then the top of the smaller heap for an odd size, or the mean of both tops for an even size.

When the window moves, the number that left may still sit deep in a heap. Leave it there, and drop it only when it reaches a top. Then add the new number to the right half and rebalance the sizes. Each number enters and leaves a heap a few times at most, so the total is O(n log k) time, O(k) space.

Take `nums = [4, 1, 2, 8]` with `k = 2`. The windows are [4, 1], [1, 2] and [2, 8]. Each has two numbers, so the smaller half is one value and the larger half is one value. Their means are (1 + 4) / 2 = 2.5, (1 + 2) / 2 = 1.5 and (2 + 8) / 2 = 5.
