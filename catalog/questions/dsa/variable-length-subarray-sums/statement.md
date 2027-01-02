You are given an array `nums` of `n` positive integers.

For each position `i`, build a window that ends at `i` and includes `i`. The window reaches back `nums[i]` steps from `i`, but it never starts before the first position. So the window starts at `max(0, i - nums[i])` and runs up to `i`.

Add up the values inside each window, then add those window sums together. Return the total.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 100`
- `1 <= nums[i] <= 1000`
