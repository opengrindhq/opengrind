You are given a list of integers `nums` and two integers, `index_diff` and `value_diff`.

Decide whether there are two different positions `i` and `j` where both of these hold:

- the positions are at most `index_diff` apart: `|i - j| <= index_diff`
- the values are at most `value_diff` apart: `|nums[i] - nums[j]| <= value_diff`

Return `true` if such a pair exists, and `false` otherwise. The picture shows the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `2 <= nums.length <= 10^5`
- `-10^9 <= nums[i] <= 10^9`
- `1 <= index_diff <= nums.length`
- `0 <= value_diff <= 10^9`
