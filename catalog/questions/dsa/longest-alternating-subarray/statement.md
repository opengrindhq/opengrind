A subarray is a run of neighbouring values taken from `nums`. A subarray counts as alternating when it has at least two values and its steps go up by exactly 1, then down by exactly 1, then up by exactly 1, and so on. For example, `[3, 4, 3, 4]` is alternating, but `[3, 4, 5]` and `[4, 3, 4]` are not.

Return the length of the longest alternating subarray in `nums`, or `-1` if there is none.

## Constraints

- `2 <= nums.length <= 100`
- `1 <= nums[i] <= 10^4`
