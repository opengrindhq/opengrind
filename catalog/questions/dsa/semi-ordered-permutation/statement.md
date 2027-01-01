You get `nums`, a permutation of the integers from 1 to `n`, where `n` is the length of the list. So each value appears exactly once.

In one move you swap two neighboring entries. You want `1` to be the first entry and `n` to be the last. The entries between them may end up in any order.

<figure data-figure="question"></figure>

Return the fewest moves that get there. If both are already in place, that is 0.

## Constraints

- `2 <= nums.length == n <= 50`
- `nums` is a permutation of the integers from 1 to `n`.
