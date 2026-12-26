You are given an array `nums` of length `n`. It holds each number from `0` to `n - 1` exactly once, in some order. So every value in `nums` is also a position in `nums`, counting from 0.

Build a new array `ans` of the same length. To fill position `i`, look at `nums[i]`. It names a position. Put the value stored at that position into `ans[i]`. In short, `ans[i] = nums[nums[i]]`.

<figure data-figure="question"></figure>

Return `ans`.

## Constraints

- `1 <= nums.length <= 1000`
- `0 <= nums[i] < nums.length`
- Every value in `nums` is distinct.
