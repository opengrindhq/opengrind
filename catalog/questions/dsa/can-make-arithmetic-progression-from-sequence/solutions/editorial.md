## Sort, then compare neighbours

If the numbers form a progression, then once they are lined up from smallest to largest, the gaps between neighbours are all equal. A progression with a negative step reads the same way when sorted, just with the gap made positive. So the sorted order is the only one worth checking.

Sort a copy of the numbers. Take the gap between the first two. Walk the rest of the list, and stop with `false` at the first neighbouring pair that differs by a different amount. If every pair matches, the answer is `true`.

Take `2, 9, 5, 6`, which has no progression. Sorted, it is `2, 5, 6, 9`. The first gap is 3. The next gap is 1, which differs, so the answer is `false` straight away.

Time is O(n log n), dominated by the sort. Space is O(n) for the sorted copy. With at most 1000 numbers, even a much slower check would pass, so the sort is the simple choice that is clearly fast enough.
