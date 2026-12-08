Given an array of integers `nums`, find every contiguous subarray whose sum is a power of 2. The powers of 2 here are 1, 2, 4, 8, and so on. A sum of 0 is not a power of 2, so a subarray that sums to 0 does not count.

Describe each subarray by its `start` and `end` positions, counting from 0, with both ends included. Return all such pairs as lists `[start, end]`, sorted by `start`, and by `end` when the starts match. If no subarray qualifies, return an empty list.

## Constraints

- `1 <= nums.length <= 2000`
- `0 <= nums[i] <= 1000`
