Consider the 0-indexed list `nums`, which holds whole numbers.

Pick three positions `i`, `j`, `k` with `i < j < k`. Those three values form a mountain when `nums[j]` is strictly greater than both `nums[i]` and `nums[k]`. The sum of the triple is `nums[i] + nums[j] + nums[k]`.

Return the smallest sum of any mountain triple. If no mountain triple exists, return -1.

## Constraints

- `3 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^8`
