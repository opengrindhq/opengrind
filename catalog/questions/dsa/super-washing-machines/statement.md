There are `n` washing machines in a row. Machine `i` holds `machines[i]` dresses.

In one move, you choose any one or more of the machines. Each chosen machine passes one dress to a machine next to it, on its left or on its right. Each one can go its own way.

All the passes in a move happen at the same time. So a machine can only pass a dress it held when the move began, but it can receive one from each side.

<figure data-figure="question"></figure>

Return the fewest moves that leave every machine holding the same number of dresses. If that can't be done, return -1.

## Constraints

- `1 <= n == machines.length <= 10^4`
- `0 <= machines[i] <= 10^5`
