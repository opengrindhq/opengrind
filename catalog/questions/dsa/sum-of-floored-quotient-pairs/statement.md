You are given an array `nums` of positive integers. For every ordered pair of indices `(i, j)`, work out `floor(nums[i] / nums[j])`. `floor` drops any fraction, so `floor(7 / 2)` is 3.

Ordered means `(i, j)` and `(j, i)` are two different pairs. A pair where `i` equals `j` counts too. Equal numbers at different indices are different too, so each of them makes its own pairs.

<figure data-figure="question"></figure>

Return the sum of all these results modulo `10^9 + 7`, because it can be very large.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^5`
