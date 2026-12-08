Alice and Bob play a game of `n` levels, always in the same order from level 0 to level `n - 1`. `possible[i]` says whether level `i` can be cleared: `1` means it can, `0` means it cannot.

Clearing a level earns the player who clears it 1 point. Failing a level costs that player 1 point. A clearable level is always cleared and an impossible level is always failed, whoever plays it.

Alice plays the levels from level 0 up to some level, and Bob plays every level after that. Each player must play at least one level.

Find the fewest levels Alice can play so that her points are strictly more than Bob's points. Return that number of levels, or `-1` if no split gives Alice more points than Bob.

## Constraints

- `2 <= possible.length <= 10^5`
- Each `possible[i]` is `0` or `1`.
