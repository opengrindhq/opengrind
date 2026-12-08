## Scan every interval for each end

For each interval, look at every interval in the list. Keep the one whose start is at least this interval's end and is the smallest so far. This is correct, and the whole list is checked once per interval. That is O(n²) time and O(1) extra space. With 20,000 intervals it is about 400 million comparisons, which is too slow.

## Sort the starts and search for each end

The starts are all different, so the question for each end is simply: which start is the first one at or after it, in sorted order? Sort the starts once, keeping each one's original index beside it. Then, for each interval, binary search the sorted starts for the first value that is at least its end. That start belongs to the partner, and its index is the one to report. If the search runs off the end of the sorted list, there is no partner and the answer is -1.

Sorting costs O(n log n), and each of the n binary searches costs O(log n). Total time is O(n log n), and the extra space for the sorted order is O(n).

Walk-through on `intervals = [[2, 2], [5, 6], [3, 4]]`. Sorted by start, the order is interval 0 (start 2), interval 2 (start 3), interval 1 (start 5). For interval 0 with end 2, the first start at or after 2 is 2, which is interval 0 itself. For interval 1 with end 6, no start reaches 6, so the answer is -1. For interval 2 with end 4, the first start at or after 4 is 5, which is interval 1. The answer is `[0, -1, 1]`.
