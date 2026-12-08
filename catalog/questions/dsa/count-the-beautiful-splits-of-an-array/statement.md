You are given an array of integers `nums`. Cut it into three parts, in order: `nums1` from the start, then `nums2`, then `nums3` up to the end. Each part has at least one element.

A cut is beautiful when the first part fits at the start of the middle part, or the middle part fits at the start of the last part. One array fits at the start of another when it is no longer than the other and its elements match the first elements of the other, in order.

Return the number of beautiful cuts.

## Constraints

- `1 <= nums.length <= 5000`
- `0 <= nums[i] <= 50`
