A group has `n` members and a list of crimes it could commit. Crime `i` needs `group[i]` members and earns `profit[i]`. A member who joins one crime can't join another.

A scheme is a set of crimes that needs at most `n` members in total and earns at least `min_profit` in total. Each crime is used at most once. The empty set needs no members and earns 0, so it is a scheme only when `min_profit` is 0.

<figure data-figure="question"></figure>

Return the number of different schemes, modulo 10^9 + 7. Two crimes with the same numbers are still two different crimes.

## Constraints

- `1 <= n <= 100`
- `0 <= min_profit <= 100`
- `1 <= group.length <= 100`
- `1 <= group[i] <= 100`
- `profit.length == group.length`
- `0 <= profit[i] <= 100`
