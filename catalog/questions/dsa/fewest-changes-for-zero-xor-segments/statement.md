You get a list of integers `nums` and a window length `k`. A window is `k` values that stand next to each other in `nums`. Its XOR is all of those values XORed together.

In one change, you replace any single value with any non-negative integer.

<figure data-figure="question"></figure>

Return the fewest changes that make the XOR of every window zero. If every window's XOR is zero already, return 0.

## Constraints

- `1 <= k <= nums.length <= 2000`
- `0 <= nums[i] < 1024`
