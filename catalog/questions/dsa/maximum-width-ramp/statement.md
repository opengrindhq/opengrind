You are given a list of integers `nums`, with positions numbered from 0.

A ramp is a pair of positions `p < q` where `nums[p] <= nums[q]`. Equal values count. Its spread is `q - p`.

<figure data-figure="question"></figure>

Return the largest spread of any ramp. If there is no ramp, return 0.

## Constraints

- `2 <= nums.length <= 5 * 10^4`
- `0 <= nums[i] <= 5 * 10^4`
