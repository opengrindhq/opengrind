You are given a list `nums` of prime numbers. For each prime `p`, find a non-negative whole number `x` such that `x | (x + 1)` equals `p`, where `|` is the bitwise OR. Among all such `x`, pick the smallest.

If no non-negative `x` gives `p`, the answer for that prime is -1.

Return a list with one answer per prime, in the same order as `nums`.

## Constraints

- `1 <= nums.length <= 100`
- `2 <= nums[i] <= 1000`
- Every `nums[i]` is a prime number.
