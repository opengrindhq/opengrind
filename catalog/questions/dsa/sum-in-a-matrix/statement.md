You are given a 2D list `nums` with one or more rows. Each row holds one or more whole numbers, and rows may have different lengths.

Play the game in rounds. In each round, take out the largest number of every row that still has a number. Among all the numbers taken out in that round, find the biggest one and add it to your score. When a row has a tie for its largest number, it does not matter which one you take. Keep playing until every row is empty.

Return the final score.

## Constraints

- `1 <= nums.length <= 300`
- `1 <= nums[i].length <= 500`
- `0 <= nums[i][j] <= 10^3`
