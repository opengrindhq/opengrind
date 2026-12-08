You get an array of integers `nums`, and two non-negative integers `index_difference` and `value_difference`.

Positions start at `0`. Find two positions `i` and `j` in the array, which may be the same position, such that both of these hold:

- The positions are far enough apart: the absolute value of `i - j` is at least `index_difference`.
- The values are far enough apart: the absolute value of `nums[i] - nums[j]` is at least `value_difference`.

Return `[i, j]` for any pair that works. If no pair works, return `[-1, -1]`.

## Constraints

- `1 <= nums.length <= 100`
- `0 <= nums[i] <= 50`
- `0 <= index_difference <= 100`
- `0 <= value_difference <= 50`
