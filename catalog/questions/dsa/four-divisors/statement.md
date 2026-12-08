You are given an array of whole numbers nums. A divisor of a number is a positive whole number that divides it with no remainder. Every number has the divisors 1 and itself, so the number 1 has just one divisor.

For each number in nums that has exactly four divisors, add the sum of its divisors to the answer. Numbers with any other count of divisors add nothing. If a value appears more than once in nums, each copy adds its own sum.

Return the answer. If no number in nums has exactly four divisors, return 0.

## Constraints

- `1 <= nums.length <= 10^4`
- `1 <= nums[i] <= 10^5`
