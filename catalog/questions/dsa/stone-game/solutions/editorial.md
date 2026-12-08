## Table of best margins over every stretch of the row

Call the most a player can finish ahead by, on a stretch of piles, the stretch's margin. The player to move takes either end pile, and then the other player plays the shorter stretch. So the margin is the better of two choices: the end pile minus the margin left for the other player on the stretch without it.

Fill a table `best[i][j]` for every stretch, from the shortest stretches to the full row. The table has about n * n / 2 cells, each taking constant time, so this is O(n^2) time and space. At 500 piles it is about 125,000 cells, which is fast enough at the limits.

## Take the heavier group of positions

Count the piles from one end, starting at 0. Put the piles at even positions in one group and the piles at odd positions in the other. Whatever the second player does, the first player can take every pile in one of these two groups. The first player picks the group with more stones.

The total is odd, so the two groups never tie. The heavier group holds more than half the stones, so the first player wins. So for every legal row the answer is `true`. The code still compares the groups, so it states the reason instead of hiding it. This is O(n) time and O(1) space.

On the first example, `piles = [2, 9, 4, 6]`:

| Group | Piles | Stones |
|---|---|---|
| Even positions | 2, 4 | 6 |
| Odd positions | 9, 6 | 15 |

The total is 21, and 2 times 15 is 30, which is more than 21, so the answer is `true`.

The table gives the same answer. For this row, `best[0][3] = max(2 - 7, 6 + 3) = 9`, which is above zero, so the first player wins.
