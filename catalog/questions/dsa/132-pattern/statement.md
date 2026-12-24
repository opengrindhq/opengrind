You are given a list of integers `nums`. Decide whether it holds a low value, then a high value, then a value strictly between the two, in that order from left to right.

More exactly: are there positions `p < q < r` with `nums[p] < nums[r] < nums[q]`? The three positions don't have to be next to each other.

Return `true` if there are, and `false` if not. Values may repeat, but equal values are not strictly between each other. A list with fewer than three values has no such three.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 2 * 10^5`
- `-10^9 <= nums[i] <= 10^9`
