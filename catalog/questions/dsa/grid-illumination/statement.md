An `n` by `n` grid has lamps on some of its cells, all switched on. `lamps[i] = [row, col]` is the position of one lamp. A position may be listed more than once, but it holds only one lamp.

A lamp lights its own cell and every cell in its row, its column and both diagonals through it. Lamps don't block each other's light.

You are given query cells, `queries[j] = [row, col]`. The same cell may be asked about more than once. Take them in order. For each one:

1. Answer `1` if the cell is lit now, or `0` if it is dark.
2. Then switch off every lamp on the query cell and on the eight cells around it. Those lamps stay off.

<figure data-figure="question"></figure>

Return the answers in query order. If there are no queries, return an empty list.

## Constraints

- `1 <= n <= 10^9`
- `0 <= lamps.length <= 2 * 10^4`
- `lamps[i].length == 2`, with `0 <= row, col < n`
- `0 <= queries.length <= 2 * 10^4`
- `queries[j].length == 2`, with `0 <= row, col < n`
