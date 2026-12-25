Alice and Bob play a game with a row of piles of stones. Pile `i` holds `piles[i]` stones. They take turns, and Alice moves first.

On a turn, a player takes all the stones in the first `X` piles still in the row. The player chooses `X`, from 1 up to `2M`, and never more than the piles left. `M` starts at 1. After each turn, `M` becomes the larger of `M` and `X`, so it never shrinks.

The game ends when no piles are left. Both players play as well as they can, each trying to collect as many stones as possible.

<figure data-figure="question"></figure>

Return the number of stones Alice collects.

## Constraints

- `1 <= piles.length <= 100`
- `1 <= piles[i] <= 10^4`
