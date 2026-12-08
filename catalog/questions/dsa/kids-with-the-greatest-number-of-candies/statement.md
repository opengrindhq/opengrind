A group of kids each hold some candies. You are given `candies`, where `candies[i]` is how many candies kid `i` holds, and `extra_candies`, the number of spare candies you have in hand.

For each kid, imagine giving them all of the spare candies, and nobody else getting any. Mark that kid `true` if they would then hold at least as many candies as every kid in the group, counting themselves. Otherwise mark them `false`. Several kids may be marked `true`.

Return the list of marks, one for each kid, in the same order as `candies`.

## Constraints

- `2 <= candies.length <= 100`
- `1 <= candies[i] <= 100`
- `1 <= extra_candies <= 50`
