You get a list `nums` of integers. For each position `i`, add up `|i - j|` over every other position `j` that holds the same value as `nums[i]`. That total goes at position `i` of the answer. If no other position holds the same value, the total is 0.

Return the answer list, one total per position. Totals can grow far beyond the range of a 32-bit integer.

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^9`
