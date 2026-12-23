You are given a list of integers `nums` and a window size `k`. The window covers `k` numbers in a row. It starts at the left end and slides one place right at a time, until it reaches the right end.

<figure data-figure="question"></figure>

Return the largest number in each window, from the leftmost window to the rightmost.

- Numbers may repeat, and may be negative.
- The window always fits, so there are `nums.length - k + 1` answers. When `k` is the whole length, there is one.

## Constraints

- `1 <= nums.length <= 10^5`
- `-10^4 <= nums[i] <= 10^4`
- `1 <= k <= nums.length`
