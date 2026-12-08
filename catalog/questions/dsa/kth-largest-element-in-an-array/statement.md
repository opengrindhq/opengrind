You are given an array of integers `nums` and an integer `k`. Return the kth largest value in the array.

Sort the values from largest to smallest and count from the top: the first value is the largest, the second is the next, and so on. A value that appears more than once takes a place for each copy, so with `9, 9, 7` in the array, the 9s take the first two places.

## Constraints

- `1 <= k <= nums.length <= 10^5`
- `-10^4 <= nums[i] <= 10^4`
