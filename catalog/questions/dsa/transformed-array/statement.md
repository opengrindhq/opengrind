You are given an integer array `nums`, and treat it as a circle: the last position is next to the first. Build a new array `result` of the same length, where each position is handled on its own, using the original `nums`:

- If `nums[i]` is positive, move `nums[i]` steps to the right, starting from position `i`. Set `result[i]` to the value found at the position where you stop.
- If `nums[i]` is negative, move the size of `nums[i]` steps to the left, starting from position `i`. Set `result[i]` to the value found at the position where you stop.
- If `nums[i]` is zero, set `result[i]` to `0`.

Moving past one end of the array continues from the other end, and a move may go around the circle more than once.

Return `result`.

## Constraints

- `1 <= nums.length <= 100`
- `-100 <= nums[i] <= 100`
