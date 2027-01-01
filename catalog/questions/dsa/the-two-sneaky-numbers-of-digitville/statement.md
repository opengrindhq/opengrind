You get a list of integers, `nums`. It should hold each number from 0 to `n - 1` exactly once.

Two different numbers each slipped in one extra time. So those two numbers appear exactly twice, every other number from 0 to `n - 1` appears once, and the list holds `n + 2` numbers. They can be in any order.

<figure data-figure="question"></figure>

Return a list of the two repeated numbers, each listed once. Either order is accepted.

## Constraints

- `2 <= n <= 100`
- `nums.length` is `n + 2`
- `0 <= nums[i] <= n - 1`
- Exactly two different numbers appear twice. Every other number from 0 to `n - 1` appears once.
