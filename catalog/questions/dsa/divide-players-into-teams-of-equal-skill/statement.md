A coach has a row of players, given as the list `skill`, where `skill[i]` is how good player `i` is. The list always has an even length. Pair every player with exactly one other player, so that each pair's combined skill is the same number.

Each pair scores the product of its two skills, and the score of the whole plan is the sum of those products. Every pairing that works gives the same sum, so return that sum. If no way of pairing gives equal combined skill, return -1.

## Constraints

- `2 <= skill.length <= 10^5`
- `skill.length` is even.
- `1 <= skill[i] <= 1000`
