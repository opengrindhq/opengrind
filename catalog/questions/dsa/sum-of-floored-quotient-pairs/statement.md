Given an array `nums`, add up `floor(nums[i] / nums[j])` over every pair of indices `(i, j)` with `0 <= i, j < nums.length`. Pairs are ordered, and a pair where `i` equals `j` counts too. `floor` drops any fraction, so `floor(7 / 2)` is 3.

The total can be very large. Return it modulo `10^9 + 7`.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^5`
