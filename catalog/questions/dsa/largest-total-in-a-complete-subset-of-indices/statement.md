You get a list `nums` of `n` positive integers. Its positions are numbered from 1, so `nums[0]` is at position 1, `nums[1]` at position 2, and so on.

<figure data-figure="question"></figure>

Two positions `i` and `j` are compatible when `i * j` is a perfect square. A set of positions is complete when every two positions in it are compatible. A single position on its own is always complete.

Choose a complete set of positions and add up the values at those positions. Return the largest total you can get.

## Constraints

- `1 <= n <= 10^4`, where `n` is the length of `nums`
- `1 <= nums[i] <= 10^9`
