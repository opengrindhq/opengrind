You are given a list `nums` of distinct positive whole numbers. Build a graph with one node per number. Two numbers are joined by an edge when their greatest common divisor is larger than 1.

Two numbers are in the same group when you can get from one to the other by following edges.

Return the number of numbers in the largest group.

## Constraints

- `1 <= nums.length <= 2 * 10^4`
- `1 <= nums[i] <= 10^5`
- All values in `nums` are different.
