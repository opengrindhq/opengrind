Let `rev(x)` be the number you get by writing the decimal digits of `x` in reverse order and dropping any leading zeros. For example, `rev(340) = 43` and `rev(7) = 7`.

You are given an array `nums` of non-negative integers, which may repeat. Two positions `i` and `j`, with `i < j`, form a **nice pair** when

`nums[i] + rev(nums[j]) = nums[j] + rev(nums[i])`

For example, 21 and 10 are nice together: `21 + rev(10) = 21 + 1 = 22`, and `10 + rev(21) = 10 + 12 = 22`.

<figure data-figure="question"></figure>

Return the number of nice pairs, or 0 if there are none. The number can be very large, so return it modulo `1,000,000,007`.

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^9`
