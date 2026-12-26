There are `3n` piles of coins on a table, and `piles[i]` is the number of coins in pile `i`. You and two others share them out over `n` rounds.

In each round, you pick any three of the piles still on the table. They need not be next to each other in `piles`. Then:

1. The first participant takes the pile with the most coins.
2. You take the pile with the second-most coins.
3. The third participant takes the pile that is left.

If two of the three piles hold the same number of coins, either one may count as the larger.

Return the largest total number of coins you can collect over all the rounds.

<figure data-figure="question"></figure>

## Constraints

- `3 <= piles.length <= 10^5`
- `piles.length % 3 == 0`
- `1 <= piles[i] <= 10^4`
