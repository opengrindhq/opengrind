A gang of `n` members can commit a list of crimes. Crime `i` brings in `profit[i]` and needs `group[i]` members to carry it out. A member who joins one crime can't join another.

A scheme is any set of crimes that earns a total profit of at least `min_profit`, and that uses at most `n` members in total. The empty set of crimes is a scheme only when `min_profit` is 0.

Return the number of schemes. Give the count modulo 10^9 + 7.

## Constraints

- `1 <= n <= 100`
- `0 <= min_profit <= 100`
- `1 <= group.length <= 100`
- `1 <= group[i] <= 100`
- `profit.length == group.length`
- `0 <= profit[i] <= 100`
