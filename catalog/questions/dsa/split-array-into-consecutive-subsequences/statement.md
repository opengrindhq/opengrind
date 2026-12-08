You are given a list `nums` of integers, sorted from smallest to largest, with repeats allowed. Split the list into one or more runs.

A run is made by taking some numbers from the list, keeping their order, so that each number in the run is exactly one more than the number before it. Every number in the list belongs to exactly one run, and every run has at least three numbers.

Return `true` if the list can be split this way, or `false` otherwise.

## Constraints

- `1 <= nums.length <= 10^4`
- `-1000 <= nums[i] <= 1000`
- `nums` is sorted from smallest to largest.
