## Try every starting value

Pick a starting index. Extend the run to the right, one value at a time, keeping the smallest and largest values seen so far. The moment they differ by more than the limit, stop. Keep the longest run found across all starting indices.

This is correct, because every run is looked at. But a run can cover most of the array, so in the worst case each start scans almost everything: O(n²) time, O(1) space. For 100,000 values that is too slow.

## Two monotonic deques over a moving window

Move a right end through the array, with a left end trailing behind it. Keep two deques of indices. The first holds indices whose values decrease from front to back, so its front is the largest value in the current run. The second holds indices whose values increase, so its front is the smallest.

When a new value arrives, pop from the back of each deque every index whose value it beats, then push the new index. A popped value can never be the largest or smallest of a run that includes the new value, so nothing is lost.

If the fronts differ by more than the limit, move the left end forward by one. Drop a deque's front when its index is now behind the left end. Repeat until the run fits.

Take `nums = [5, 9, 5, 1]` with a limit of 4. After the first three values the largest deque holds indices 1 and 2 (values 9 and 5), and the smallest holds index 2 (value 5). The difference of the fronts is 4, so the run is 3 long. The 1 arrives: the fronts are 9 and 1, a difference of 8. Moving the left end past index 0 and then index 1 brings the window to indices 2 and 3, with values 5 and 1, a difference of 4. The best run is 3.

Each index enters and leaves each deque at most once, so the work is O(n) time. The deques hold up to n indices, so space is O(n).
