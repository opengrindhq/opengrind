You are given a list of positive integers `nums`. A divisor of a number is a positive integer that divides it with nothing left over. So 1 and the number itself are always divisors.

<figure data-figure="question"></figure>

For each number in `nums` that has exactly four divisors, add up those four divisors. Return the total over the whole list.

A number that appears more than once is added once for each copy. If no number has exactly four divisors, return 0.

## Constraints

- `1 <= nums.length <= 10^4`
- `1 <= nums[i] <= 10^5`
