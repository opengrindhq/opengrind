You are given a list of whole numbers, `nums`, and a whole number `k`.

A stretch of `nums` (a run of consecutive elements) is called equal when all of its values are the same. The empty stretch counts as equal too.

You may delete up to `k` elements from `nums`. After the deletions, the remaining elements keep their order, and you want a stretch of them that is equal and as long as possible.

Return the length of the longest equal stretch you can make this way.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= nums.length`
- `0 <= k <= nums.length`
