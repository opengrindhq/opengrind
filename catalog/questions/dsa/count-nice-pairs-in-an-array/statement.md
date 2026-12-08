Let `rev(x)` be the number whose decimal digits are those of `x` in reverse order, with any leading zeros dropped. For example, `rev(340) = 43` and `rev(7) = 7`.

You are given an array `nums` of non-negative integers. Two positions `i` and `j`, with `i < j`, form a nice pair when `nums[i]` plus `rev(nums[j])` is the same number as `nums[j]` plus `rev(nums[i])`.

Report how many such pairs exist. That total can grow very large, so give it modulo `1,000,000,007`.

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^9`
