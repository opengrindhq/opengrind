Ada and Ben play a game on a row of `n` stones. Ada moves first, and then they take turns. `stones[i]` is the value of the stone at index `i`, counting from the left.

On a turn, while more than one stone is in the row, the player chooses a number `x` greater than 1 and removes the `x` leftmost stones. The player adds the sum of their values to their own score. Then one new stone is placed at the left end of the row, with that sum as its value. The game stops when a single stone is left.

Each player plays to win. Ada wants her score minus Ben's score to be as large as possible, and Ben wants it as small as possible.

Return the score difference, Ada's minus Ben's, when both play perfectly.

## Constraints

- `2 <= stones.length <= 10^5`
- `-10^4 <= stones[i] <= 10^4`
