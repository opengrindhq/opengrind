You are given an array `nums` that holds every integer from 1 to n exactly once, where n is its length.

Choose four positions `i`, `j`, `k`, `l` with `i < j < k < l`. They form a group when `nums[i] < nums[k] < nums[j] < nums[l]`: the values go low, high, middle, highest.

<figure data-figure="question"></figure>

Return the number of groups, or 0 if there are none. Two groups are different when at least one position differs. Positions start at 0.

## Constraints

- `4 <= nums.length <= 4000`
- `1 <= nums[i] <= nums.length`
- Every value from 1 to `nums.length` appears exactly once in `nums`.
