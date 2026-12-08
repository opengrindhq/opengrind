You are given a list `nums` whose every entry is a prime number. Build a list `ans` of the same length. For each position `i`, `ans[i]` must be the smallest non-negative whole number `x` for which `x` OR `x + 1` equals `nums[i]`, where OR is the bitwise OR of the two numbers.

If no such `x` exists for a position, put -1 there.

Return the list `ans`.

## Constraints

- `1 <= nums.length <= 100`
- `2 <= nums[i] <= 10^9`
- `nums[i]` is a prime number.
