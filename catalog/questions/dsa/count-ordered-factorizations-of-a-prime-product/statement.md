You are given a list `nums` of N positive integers. Let `X` be the product of prime powers: the first prime raised to `nums[0]`, times the second prime raised to `nums[1]`, and so on.

Count the sequences of integers, each greater than 1, whose product is `X`. Order matters, so two sequences with the same numbers in a different order count separately. A sequence may have any length from one up to the largest possible.

Return the count modulo 1000000007.

## Constraints

- `2 <= nums.length <= 500`
- `1 <= nums[i] <= 99`
- The sum of `nums` is at most 400.
