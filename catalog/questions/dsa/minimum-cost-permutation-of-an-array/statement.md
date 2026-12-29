You are given an array `nums` of length `n`. It holds each integer from `0` to `n - 1` exactly once, in any order.

Arrange the integers from `0` to `n - 1` in a list `perm`, using each one once. Read `perm` as a loop: after its last entry comes its first again.

Going from an entry `a` to the next entry `b` costs `|a - nums[b]|`, the gap between `a` and the number `nums` holds at index `b`. The cost of the loop is the sum of its `n` steps, including the step from the last entry back to the first.

<figure data-figure="question"></figure>

Return the `perm` whose loop costs the least. If several share that cost, return the lexicographically smallest one: the one with the smaller entry at the first position where they differ.

## Constraints

- `2 <= nums.length <= 14`
- `nums` holds each integer from `0` to `nums.length - 1` exactly once.
