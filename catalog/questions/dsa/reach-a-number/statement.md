You stand at 0 on a number line that goes on forever both ways. You want to land exactly on `target`.

Your moves are numbered 1, 2, 3 and so on, and you make them in that order. Move `i` covers exactly `i` units. For each move, you choose to go left or right.

<figure data-figure="question"></figure>

Return the fewest moves after which you stand on `target`. Passing over it doesn't count: the last move must end there. The target can be negative, but it is never 0. Some number of moves always works.

## Constraints

- -10^9 <= target <= 10^9
- target != 0
