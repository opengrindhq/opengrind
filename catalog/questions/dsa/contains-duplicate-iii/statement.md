You get a list of integers `nums` and two integers `index_diff` and `value_diff`.

Decide whether there are two different positions `i` and `j` in the list such that both of these hold:

- the positions are at most `index_diff` apart, so `|i - j| <= index_diff`, and
- the values there are at most `value_diff` apart, so `|nums[i] - nums[j]| <= value_diff`.

Return `true` if such a pair exists, and `false` otherwise.

## Constraints

- `2 <= nums.length <= 10^5`
- `-10^9 <= nums[i] <= 10^9`
- `1 <= index_diff <= nums.length`
- `0 <= value_diff <= 10^9`
