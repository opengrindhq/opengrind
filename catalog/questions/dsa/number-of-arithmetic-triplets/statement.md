An array of strictly increasing integers `nums` and a positive integer `diff` are given.

Three indices `(i, j, k)` form an arithmetic sequence of length three when:
- The first index precedes the second, which precedes the third: `i < j < k`
- The step from the first value to the second equals `diff`: `nums[j] - nums[i] == diff`
- The step from the second value to the third also equals `diff`: `nums[k] - nums[j] == diff`

Count and return how many such index triplets exist in `nums`.

## Constraints

- `3 <= nums.length <= 200`
- `0 <= nums[i] <= 200`
- `1 <= diff <= 50`
- `nums` is strictly increasing.
