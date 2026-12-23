You are given `nums`, a list of `k` lists of integers. Each list is sorted in non-decreasing order.

A range `[a, b]` holds every integer from `a` to `b`, both included. Its width is `b - a`.

Find the narrowest range that holds at least one number from every list. If several ranges are equally narrow, choose the one with the smallest `a`.

<figure data-figure="question"></figure>

Return the range as `[a, b]`. The two ends may be the same number. A number may repeat, within a list or across lists.

## Constraints

- `nums.length == k`
- `1 <= k <= 3500`
- `1 <= nums[i].length <= 50`
- `-10^5 <= nums[i][j] <= 10^5`
- Each `nums[i]` is sorted in non-decreasing order.
