You are given a 2D list `nums` of whole numbers. Its rows may have different lengths.

<figure data-figure="question"></figure>

You play a game in rounds. In each round:

- Take the largest number out of every row that still has numbers. If a row holds its largest number more than once, take any one copy.
- Add the biggest of the numbers you just took to your score. The others are gone and score nothing.

The game ends when every row is empty. Return the final score.

## Constraints

- `1 <= nums.length <= 300`
- `1 <= nums[i].length <= 500`
- `0 <= nums[i][j] <= 1000`
