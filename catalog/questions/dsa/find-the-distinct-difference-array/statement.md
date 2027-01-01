You are given a list of integers, `nums`. Each index splits it in two. The left part runs from the start up to and including that index. The right part is everything after it.

Count the distinct values in each part. A value that repeats inside a part counts once there. A value found in both parts counts once in each.

<figure data-figure="question"></figure>

Return a list `diff` of the same length as `nums`. `diff[i]` is the left part's count minus the right part's count at index `i`. At the last index the right part is empty, so its count is 0.

## Constraints

- `1 <= nums.length <= 50`
- `1 <= nums[i] <= 50`
