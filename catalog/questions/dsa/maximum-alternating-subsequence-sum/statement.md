You are given a list of positive integers, `nums`. Choose a subsequence: keep some of the numbers, drop the rest, and leave the kept ones in their original order.

Number the kept ones 0, 1, 2 and so on. Those at even positions are added to the score, and those at odd positions are taken away. So keeping `6, 2, 8` scores `6 - 2 + 8 = 12`.

<figure data-figure="question"></figure>

Return the highest score any choice can reach. Keeping nothing scores 0.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^5`
