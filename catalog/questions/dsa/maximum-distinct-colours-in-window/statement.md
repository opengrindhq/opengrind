There are several balls in a row. Ball `i` has the colour `colours[i]`, given as a number. Balls with the same number have the same colour.

Choose a **run**: `k` balls that stand next to each other. Then you may repaint at most one ball of the run, in any colour you like.

<figure data-figure="question"></figure>

Return the largest number of different colours a run can show, over every choice of run and repaint.

## Constraints

- `1 <= k <= colours.length`
- `1 <= colours.length <= 10^5`
- `1 <= colours[i] <= 10^9`
