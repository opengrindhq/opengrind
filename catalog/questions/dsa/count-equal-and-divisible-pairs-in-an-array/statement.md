You are given a list of integers `nums` and a positive integer `k`. Positions are counted from 0.

A pair is two positions `i` and `j` with `i < j`. Return how many pairs follow both rules:

- The values are equal: `nums[i] == nums[j]`.
- The product of the positions, `i * j`, is a multiple of `k`. Remember that 0 is a multiple of every `k`.

<figure data-figure="question"></figure>

A position can be in more than one pair. If no pair follows both rules, return 0.

## Constraints

- `1 <= nums.length <= 100`
- `1 <= nums[i] <= 100`
- `1 <= k <= 100`
