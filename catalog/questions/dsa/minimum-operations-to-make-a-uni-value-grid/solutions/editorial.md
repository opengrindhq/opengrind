## Try every possible target

First check the remainders. Every cell must leave the same remainder when divided by x, because a move never changes it. If two cells differ, the answer is -1.

Otherwise, turn each cell into its step count, its value divided by x. Try every integer target between the smallest and largest step count. For each target, add up how many steps every cell needs to reach it, and keep the smallest total.

This is correct, since each total is easy to compute. But the number of targets grows with the spread of the values, and each target costs one pass over all the cells. With a wide spread and many cells, the work gets large. O(V × N) time, where V is the spread of step counts and N is the number of cells, and O(N) space.

## Sort the step counts and use the middle one

Keep the same remainder check. Then sort the step counts and take the middle one as the target. The total distance from every step count to the middle is the least possible, so that total is the answer.

Take the first example, `grid = [[3, 9, 6]]`, x = 3. The step counts are 1, 3, 2. Sorted, they are 1, 2, 3, and the middle is 2, which means the value 6.

| Target (step count) | Value | Total steps |
|---|---|---|
| 1 | 3 | 0 + 2 + 1 = 3 |
| 2 | 6 | 1 + 1 + 0 = 2 |
| 3 | 9 | 2 + 0 + 1 = 3 |

The middle target gives the smallest total, 2. Sorting costs O(N log N) time, and the sum is one more pass. O(N) space for the step counts.
