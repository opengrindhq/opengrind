Alice and Bob play a game with one number on a board. It starts at `n`. Alice moves first, and then they take turns.

On a turn, the player picks a whole number `x` that divides the number on the board evenly. `x` must be at least 1 and smaller than the number on the board. The player then subtracts `x` from the number on the board.

<figure data-figure="question"></figure>

A player who has no move on their turn loses.

Both players play as well as they can. Return `true` if Alice wins, and `false` if Bob wins.

## Constraints

- `1 <= n <= 1000`
