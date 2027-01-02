A workshop has `k` machines that make the same alloy from `n` metals. Machines and metals are numbered from 0. Making one alloy on machine `i` uses `composition[i][j]` units of every metal `j`.

The workshop already has `stock[j]` units of metal `j`, which are free to use. It can buy more: one unit of metal `j` costs `cost[j]` coins. It may spend at most `budget` coins in total.

Choose one machine and make every alloy on it. Return the largest number of alloys the workshop can make. If no machine can make even one, return `0`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n, k <= 100`
- `0 <= budget <= 10^8`
- `composition` has `k` rows, and each row has `n` values
- `1 <= composition[i][j] <= 100`
- `stock` and `cost` each have `n` values
- `0 <= stock[j] <= 10^8`
- `1 <= cost[j] <= 100`
