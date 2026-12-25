You get a list of positive integers `nums`, indexed from 0, and an index `k`. Values may repeat.

A window is a run of neighbouring positions, from index `i` to index `j`, with `i <= j`. Its score is its smallest value times its length: `min(nums[i..j]) * (j - i + 1)`.

A window is good when it includes position `k`: `i <= k <= j`.

<figure data-figure="question"></figure>

Return the largest score of any good window.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 2 * 10^4`
- `0 <= k < nums.length`
