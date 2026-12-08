You are given a 0-indexed array of integers `nums`. Call a pair of positions `(i, j)` with `i < j` a bad pair when the difference between the values at those positions is not equal to the difference between the positions themselves. In other words, the pair is bad when `j - i` differs from `nums[j] - nums[i]`.

Return the number of bad pairs in `nums`.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
