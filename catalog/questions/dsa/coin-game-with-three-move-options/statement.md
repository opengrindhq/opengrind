Two players, X and Y, play a coin game. The game starts with `n` coins. X moves first, then the players alternate. On each turn a player takes exactly `a` coins, exactly `b` coins, or exactly 1 coin. A player who cannot make a move loses. Both players play as well as they can.

Return 1 if X wins, or 0 if Y wins.

The values `a` and `b` may be equal, and either may be larger than `n`, in which case that move is not available.

## Constraints

- `1 <= n <= 10^5`
- `1 <= a <= 10^5`
- `1 <= b <= 10^5`
