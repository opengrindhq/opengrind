## Play every line

On a turn, the player to move picks `X` between 1 and `2M`, takes those piles, and sets `M` to the larger of `M` and `X`. Then the other player faces the rest of the row. Trying every `X` on every turn, and letting each side choose its best reply, gives the answer. The number of lines of play grows very fast with the number of piles, so this is only good for very short rows.

## Fill a table of states from the end

Two facts describe a turn: the position `i` in the row, and the limit `M`. Let `best[i][M]` be the most stones the player to move collects from pile `i` onward. Let `rest[i]` be the stones from pile `i` to the end.

If the player takes `X` piles, the other player then faces position `i + X` with limit `max(M, X)`, and collects `best[i + X][max(M, X)]`. The player keeps whatever stones in the rest of the row the other player does not collect. So:

`best[i][M]` = the largest value of `rest[i] − best[i + X][max(M, X)]` over `X` from 1 to `min(2M, n − i)`.

Fill the table from the last pile back to the first. The answer is `best[0][1]`. There are about n² states, each with up to n choices, so this takes O(n³) time and O(n²) space. With `n` at most 100, that is quick.

Walk through `[4, 1, 6]`. The stones left are `rest = 11, 7, 6` from each position. From position 2 the only move is one pile, so `best[2][·] = 6`. From position 1 with limit 1, `best[1][1] = 7`. From position 0 with limit 1:

- Taking one pile gives 11 − `best[1][1]` = 11 − 7 = 4.
- Taking two piles gives 11 − `best[2][2]` = 11 − 6 = 5.

The answer is 5.
