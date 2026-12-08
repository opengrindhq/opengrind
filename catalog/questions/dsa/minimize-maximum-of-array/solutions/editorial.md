## Try each target from the bottom up

A target works when no leading group holds more units than the target allows for its length. In other words, the sum of the first k values must be at most target times k. Units only move left, so no group can lose units, and this test is exact. Try targets 0, 1, 2, and so on until one works. This is correct, but the answer can be near a billion, so the loop can run about that many times: O(n · answer) time, O(1) extra space.

## Binary search on the target

If a target works, every larger target works too. So the search can cut the range in half each time, between 0 and the largest value. That takes about 30 rounds, each one a pass over the array: O(n · log(max(nums))) time, O(1) extra space.

## Rounded-up averages of the leading groups

Solve the test directly. The first k values hold a fixed total of units. Units only move left, so that total cannot be spread thinner than its average. The answer must be at least the average of every leading group, rounded up. Those averages are also enough: a target equal to the largest of them passes every group test. So the answer is the largest rounded-up average.

Walk through `[5, 1, 6]`:

- The first group is `5`, with average 5.
- The first two values have total 6, with average 3.
- All three have total 12, with average 4.

The largest is 5. Target 5 works: move 4 units from the last value to the middle one, giving `5, 5, 2`.

This is one pass with a running total: O(n) time, O(1) extra space.
