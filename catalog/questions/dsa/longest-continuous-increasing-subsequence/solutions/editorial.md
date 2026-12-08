## Keep a running count

Walk the array once from left to right, keeping the length of the run you are in. Compare each value with the one before it. If it is greater, the run grows by one. If not, a new run starts, so the count goes back to one. Keep the best count seen so far. Time O(n), space O(1).

This works because whether a value extends a run depends only on the value just before it. Once a run breaks, nothing before the break can help the runs after it.

The obvious alternative is to start from every position and measure how far the rise goes. That is also correct. But it measures the same rise again from each of its starting points, so it is quadratic in the worst case, where the whole array rises: about 50 million comparisons at 10,000 values.

Walkthrough on `[4, 5, 1, 2, 3, 0]`:

- Start: run 1, best 1.
- 5 is greater than 4: run 2, best 2.
- 1 is not greater than 5: run 1.
- 2 is greater than 1: run 2, best still 2.
- 3 is greater than 2: run 3, best 3.
- 0 is not greater than 3: run 1.

The answer is 3, from the run 1, 2, 3.
