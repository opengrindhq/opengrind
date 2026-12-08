You are given an integer array `nums`. In one step you merge two neighbours. The pair you must merge is the adjacent pair with the smallest sum. If several pairs share that smallest sum, merge the leftmost one. Merging replaces the two values with one value, their sum, so the array gets one element shorter.

Return the number of steps it takes until the array is non-decreasing, meaning each value is at least as large as the value before it. An array that is already non-decreasing needs zero steps.

## Constraints

- `1 <= nums.length <= 50`
- `-1000 <= nums[i] <= 1000`
