## Count each value

The largest value n sets everything. A good list has exactly n + 1 values, so if the length is different, the answer is no straight away.

If the length fits, count how often each value appears. Then look at the counts. Each value from 1 to n-1 must appear exactly once. The value n must appear exactly twice. Any other count means the list is not good.

Take `[4, 2, 1, 4, 3]` from the first example. The largest value is 4, so the list needs 5 values. It has 5. The counts are 1 once, 2 once, 3 once and 4 twice. Every count matches, so the answer is true.

Now `[5, 1, 2, 2, 4]`. The largest value is 5, so the list needs 6 values. It has only 5, so the answer is false before any count is checked.

The work is one pass to find the largest value, one pass to count, and one pass over the counts. Once the length check passes, the list has n + 1 values, so time and space are both O(n) in the largest value, which is also the list length. The values stay at or below 200, so this is small.
