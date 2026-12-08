You are given a permutation `nums` of the integers from 1 to n, where n is the length of the array. Every value appears exactly once.

Positions start at 0. Count the groups of four positions `i`, `j`, `k`, `l` with `i < j < k < l` that satisfy `nums[i] < nums[k] < nums[j] < nums[l]`.

Return the number of such groups.

## Constraints

- `4 <= nums.length <= 4000`
- `1 <= nums[i] <= nums.length`
- Every value from 1 to `nums.length` appears exactly once in `nums`.
