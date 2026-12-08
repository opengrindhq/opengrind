You are given a list `nums` of integers, a value `key` that appears in `nums`, and a distance `k`. An index `i` counts as k-distant when there is some index `j` with `nums[j]` equal to `key` and `|i - j| <= k`. The index `j` may be the same as `i`.

Return every k-distant index, sorted in increasing order.

## Constraints

- `1 <= nums.length <= 1000`
- `1 <= nums[i] <= 1000`
- `key` is a value that appears in `nums`.
- `1 <= k <= nums.length`
