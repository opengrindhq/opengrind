You are given an array `nums` of positive integers, and two integers `low` and `high`.

A pair is two different positions `i < j`. The pair is nice when the bitwise XOR of `nums[i]` and `nums[j]` is at least `low` and at most `high`. XOR compares two numbers in binary and gives a 1 in each place where their digits differ.

<figure data-figure="question"></figure>

Return the number of nice pairs. Values may repeat, and pairs at different positions count separately.

## Constraints

- `1 <= nums.length <= 2 * 10^4`
- `1 <= nums[i] <= 2 * 10^4`
- `1 <= low <= high <= 2 * 10^4`
