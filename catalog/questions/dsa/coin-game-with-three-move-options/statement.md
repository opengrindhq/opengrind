Two players, X and Y, share a pile of `n` coins. X moves first, and then they take turns.

On each turn, a player takes exactly 1 coin, exactly `a` coins or exactly `b` coins. A player can't take more coins than the pile holds. A player who can't move loses, so whoever takes the last coin wins. Both players play as well as they can.

Return 1 if X wins, or 0 if Y wins.

The picture shows the first example: the pile, and the three takes a turn may choose from.

<figure data-figure="question"></figure>

The values `a` and `b` may be equal, and either may be 1. Either may also be larger than `n`.

## Constraints

- `1 <= n <= 10^5`
- `1 <= a <= 10^5`
- `1 <= b <= 10^5`
