You get a list `nums` of positive integers and a list `queries` of positions.

Take every pair of positions `i` and `j` with `i < j`, and find the greatest common divisor of the two numbers there. Collect one value per pair, counting repeats, and sort the values in ascending order. The sorted list has `n * (n - 1) / 2` values, where `n` is the length of `nums`.

For each query, take the value at that position in the sorted list. Positions start at `0`. Return the answers in the same order as the queries.

## Constraints

- `2 <= nums.length <= 10^5`
- `1 <= nums[i] <= 5 * 10^4`
- `1 <= queries.length <= 10^5`
- `0 <= queries[i] < nums.length * (nums.length - 1) / 2`
