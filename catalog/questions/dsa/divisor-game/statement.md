Alice and Bob play a game on a board that shows one whole number, `n`. Alice moves first, and then they take turns.

On a turn, the player picks a number `x` that is greater than 0, smaller than the number on the board, and divides it evenly. The board number then drops by `x`. A player with no legal move on their turn loses.

Return `true` if Alice wins when both players play as well as they can, and `false` otherwise.

## Constraints

- `1 <= n <= 1000`
