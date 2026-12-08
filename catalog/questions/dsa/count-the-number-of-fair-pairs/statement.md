You are given a list `nums` of integers and two bounds, `lower` and `upper`.

A pair of positions `i` and `j` is fair when `i` comes before `j` and the sum of the two numbers at those positions lies from `lower` up to `upper`, both included. Two different positions can hold equal numbers, and they still form their own pair.

Return how many pairs are fair. The count can be larger than a 32-bit integer.

## Constraints

- `1 <= nums.length <= 10^5`
- `-10^9 <= nums[i] <= 10^9`
- `-10^9 <= lower <= upper <= 10^9`
