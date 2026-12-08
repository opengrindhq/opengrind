There are `n` washing machines in a row. Machine `i` holds `machines[i]` dresses.

In one move you choose any group of machines, from one machine up to all of them. Every machine in the group passes one dress to a neighbour, on its left or its right. A machine can only pass a dress it holds at the start of that move. All the passes in a move happen at the same time.

Return the fewest moves that leave every machine holding the same number of dresses. If that cannot be done, return -1.

## Constraints

- `1 <= n == machines.length <= 10^4`
- `0 <= machines[i] <= 10^5`
