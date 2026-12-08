There are `3 * n` piles of coins on a table. In each round, you pick any three of the piles still on the table (they need not be next to each other in `piles`) and hand them out among three participants:

1. The first participant takes the pile containing the most coins among the three.
2. You take the pile with the second-highest coin count.
3. The third participant takes the remaining pile.

This process repeats for `n` rounds until all piles have been claimed.

Each element in `piles` specifies how many coins are in that pile. If two chosen piles hold the same number of coins, it does not matter which one counts as the larger. Return the largest total number of coins you can collect over all rounds.

## Constraints

- `3 <= piles.length <= 10^5`
- `piles.length % 3 == 0`
- `1 <= piles[i] <= 10^4`
