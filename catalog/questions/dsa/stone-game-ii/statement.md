Two players, Alice and Bob, share a row of piles. Pile `i` holds `piles[i]` stones. Alice moves first, and then they alternate.

On a turn, the player takes every stone from the first `X` piles still left in the row, for some `X` with `1 <= X <= 2M`. The value `M` starts at 1. After each turn it becomes the larger of `M` and `X`. Play ends when no piles remain. Both players play as well as they can, each aiming to collect as many stones as possible.

Return the most stones Alice can collect.

## Constraints

- `1 <= piles.length <= 100`
- `1 <= piles[i] <= 10^4`
