## Check each run of k values

Take each run of k neighboring values in turn. A run counts when all of its values are different, which is when putting them in a set leaves k items. Keep the largest sum of the runs that count, and return 0 if none does.

This is correct and easy to check, but each run costs k steps to build and check, so the time is O(n × k) and the space is O(k).

## Slide a window of k values and count each value

Move a window of length k across the array, one step at a time. Keep three things: the sum of the values in the window, a count of how many times each value appears in it, and the best valid sum so far.

On each step the window gains one value at the front and loses one at the back. Add the new value to the sum and the counts. If the window is now longer than k, take the value that falls out off the sum and the counts. A count that drops to zero is removed, so the number of entries is the number of distinct values in the window.

The window is all different exactly when it holds k distinct values, so check that count. If it is k, the window's sum is a candidate for the answer.

Take example 1, `[3, 1, 4, 1, 5]` with k = 2.

- The window `[3, 1]` has sum 4 and two distinct values. The best is 4.
- Add 4 and remove 3. The window `[1, 4]` has sum 5 and two distinct values. The best is 5.
- Add 1 and remove 1. The window `[4, 1]` has sum 5 and two distinct values. The best stays 5.
- Add 5 and remove 4. The window `[1, 5]` has sum 6 and two distinct values. The best is 6.

The answer is 6. Each value enters and leaves once, so the time is O(n), and the counts hold at most k entries, so the space is O(k).

A valid run can sum to about 5 billion (100,000 different values, each up to 100,000), so the total needs a 64-bit integer.
