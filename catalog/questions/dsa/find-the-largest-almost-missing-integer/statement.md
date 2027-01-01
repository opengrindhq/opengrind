You are given a list of integers `nums` and a window size `k`. A window is a run of `k` numbers that sit next to each other in `nums`. There is one window for each place it can start, so `nums.length - k + 1` in all.

A number is almost missing when exactly one window holds it. If a window holds several copies of a number, that is still one window.

Return the largest almost missing number, or -1 when there is none.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 50`
- `0 <= nums[i] <= 50`
- `1 <= k <= nums.length`
