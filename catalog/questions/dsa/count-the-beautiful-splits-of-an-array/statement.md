You are given an array of integers `nums`. Cut it into three parts, in order: `nums1`, then `nums2`, then `nums3`. Together they use the whole array, and each part has at least one element.

One part fits at the start of another when it is no longer than the other and its elements match the other's first elements, in order.

A cut is beautiful when at least one of these holds:

- `nums1` fits at the start of `nums2`.
- `nums2` fits at the start of `nums3`.

<figure data-figure="question"></figure>

Return the number of beautiful cuts. A cut where both hold counts once. If the array has fewer than three elements, there is no cut, so return `0`.

## Constraints

- `1 <= nums.length <= 5000`
- `0 <= nums[i] <= 50`
