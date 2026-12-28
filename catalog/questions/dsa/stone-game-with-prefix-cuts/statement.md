Ada and Ben play a game on a row of stones. `stones[i]` is the value of the stone at index `i`, counting from the left. Values can be negative.

Ada moves first, and then they take turns. While more than one stone is in the row, the player whose turn it is must:

1. Choose a number `x` greater than 1, and remove the `x` leftmost stones.
2. Add the sum of their values to their own score.
3. Place one new stone, worth that sum, at the left end of the row.

The game stops when a single stone is left.

<figure data-figure="question"></figure>

Ada wants her score minus Ben's score to be as large as possible. Ben wants it as small as possible.

Return the score difference, Ada's minus Ben's, when both play perfectly.

## Constraints

- `2 <= stones.length <= 10^5`
- `-10^4 <= stones[i] <= 10^4`
