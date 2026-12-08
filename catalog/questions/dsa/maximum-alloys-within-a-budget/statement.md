A workshop makes alloys on machines. It works with `n` metal types, numbered from 0, and has `k` machines, numbered from 0. Making one alloy on machine `i` uses `composition[i][j]` units of metal type `j`, for every metal type `j`.

The workshop starts with `stock[j]` units of metal type `j`. Any units it still needs must be bought, and one unit of metal type `j` costs `cost[j]` coins. The coins spent in total may not go over `budget`.

Choose one machine and use only that machine. Return the most alloys the workshop can make without spending more than `budget` coins. Units already in stock cost nothing.

## Constraints

- `1 <= n, k <= 100`
- `0 <= budget <= 10^8`
- `composition` has `k` rows, and each row has `n` values
- `1 <= composition[i][j] <= 100`
- `stock` and `cost` each have `n` values
- `0 <= stock[j] <= 10^8`
- `1 <= cost[j] <= 100`
