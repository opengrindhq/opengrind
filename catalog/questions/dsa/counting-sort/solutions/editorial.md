## Count each value, then write them out

The values are integers between -10000 and 10000, so there are at most 20001 possible values. Comparing pairs is not needed. Give each possible value its own counter.

First find the smallest value `lo` and the largest `hi`. Make a counter list of length `hi - lo + 1`. Shift each value by `lo` so the smallest value lands at index 0: the value `x` goes to index `x - lo`. Adding one to that counter for every element of `arr` gives the number of times each value appears.

Then walk the counters from index 0 upward. Index `i` stands for the value `i + lo`, so write that value as many times as its counter says. The output comes out in non-decreasing order.

Walkthrough on `[5, -3, 0, 5, 2]`: `lo` is -3 and `hi` is 5, so the counter list has 9 slots. Value 5 goes to index 8, -3 to index 0, 0 to index 3, and 2 to index 5. The counters are 1, 0, 0, 1, 0, 1, 0, 0, 2. Walking them gives -3, 0, 2, 5, 5.

Complexity: one pass to find the range, one pass to count, and one walk over the counters that writes n values in total. Time is O(n + k), where k = hi - lo + 1 is at most 20001. Space is O(n + k) for the output and the counters.

The values are bounded, which is what makes this fast. If the range were huge compared with n, a comparison sort would be the better choice.
