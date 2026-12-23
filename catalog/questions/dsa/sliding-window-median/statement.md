You are given a list of integers `nums` and a window size `k`. The window covers `k` numbers in a row. It starts at the left end and slides one place right at a time, until it reaches the right end.

<figure data-figure="question"></figure>

Return the median of each window, from the leftmost window to the rightmost.

- The median is the middle number once the window's numbers are put in order.
- When `k` is even there are two middle numbers, and the median is their average.
- Numbers may repeat, and may be negative.
- An answer within `10^-5` of the true median is accepted.

## Constraints

- `1 <= k <= nums.length <= 10^5`
- `-2^31 <= nums[i] <= 2^31 - 1`
