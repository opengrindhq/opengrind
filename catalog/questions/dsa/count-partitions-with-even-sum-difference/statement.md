You get a list `nums` of `n` whole numbers. A cut, also called a partition, splits it in two after some position `i`. The left part is `nums[0]` through `nums[i]`, and the right part is every number after that. Neither part may be empty, so `0 <= i <= n - 2`.

A cut counts when the sum of the left part minus the sum of the right part is even. Zero and negative even numbers are even too.

<figure data-figure="question"></figure>

Return how many cuts count.

## Constraints

- `2 <= nums.length <= 100`
- `1 <= nums[i] <= 100`
