## Add up every run

A run is a block of numbers from some start to some end. Checking every run is correct: for each start, add the numbers after it one at a time, and keep the largest absolute total. With 100,000 numbers that is about five billion additions, so the time is O(n²) and the space is O(1).

## Highest running total minus lowest

Walk the list as a running total, starting at zero and adding each number in turn. The sum of any run is the total after its last number minus the total just before its first number. Both of those totals are on the walk, counting the starting zero.

So the largest absolute run sum is the largest total on the walk minus the smallest one. Track both while walking. Whichever way the best run points, the gap between the two totals is its absolute sum.

Here is the walk on the first example, `nums = [3, -1, 4, -6, 2]`:

| Step | Number | Total | Highest | Lowest | Highest minus lowest |
|---|---|---|---|---|---|
| start | | 0 | 0 | 0 | 0 |
| 1 | 3 | 3 | 3 | 0 | 3 |
| 2 | -1 | 2 | 3 | 0 | 3 |
| 3 | 4 | 6 | 6 | 0 | 6 |
| 4 | -6 | 0 | 6 | 0 | 6 |
| 5 | 2 | 2 | 6 | 0 | 6 |

The answer is 6. Each step does a fixed amount of work, so the time is O(n) and the space is O(1).
