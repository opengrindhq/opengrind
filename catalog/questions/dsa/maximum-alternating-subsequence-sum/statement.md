You are given a list of positive whole numbers. Choose a subsequence: keep some of the numbers, drop the rest, and keep the original order. Number the chosen numbers from 0 in the order they appear. A chosen number at an even position is added to the score, and a chosen number at an odd position is taken away from it.

Return the highest score any choice can reach. Choosing nothing scores 0.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^5`
