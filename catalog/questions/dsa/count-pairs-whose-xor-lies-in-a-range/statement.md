You are given a 0-indexed array `nums` of positive integers, and two integers `low` and `high`.

A pair is two different positions `i` and `j` with `i < j`. The pair is nice when the bitwise XOR of its two values is at least `low` and at most `high`.

Return the number of nice pairs.

## Constraints

- `1 <= nums.length <= 2 * 10^4`
- `1 <= nums[i] <= 2 * 10^4`
- `1 <= low <= high <= 2 * 10^4`
