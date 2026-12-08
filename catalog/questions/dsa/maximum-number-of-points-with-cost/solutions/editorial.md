## Check every column in the row above

Each row gets one pick. The cell chosen in a row can come from any column of the row above, and it pays the distance between the two columns. So for each cell, try every cell in the row above, subtract the distance, and keep the best. Carry that best score into the next row.

This is correct, since every pick is considered, but each row costs about `n²` steps. With 10⁵ cells in a square grid, or two rows of 50,000 cells, that is too slow. Time is O(m n²) and space is O(n).

## Sweep each row from both sides

Let `best[c]` be the highest score that ends at column `c` in the row just finished. For the next row, the score that can be carried into column `c` comes from some column `k`, and it loses `|c - k|` points. Split this into two cases.

For `k <= c`, the loss is `c - k`. Sweep from the left: `fromLeft[c] = max(best[c], fromLeft[c - 1] - 1)`. Each step to the right loses one point, so the running value stays correct.

For `k >= c`, do the same from the right: `fromRight[c] = max(best[c], fromRight[c + 1] - 1)`.

The new score of a cell is its own value plus the larger of the two sweeps. Time is O(m n) and space is O(n). The tallest grid's answer is 10 billion, so the total needs 64-bit integers.

Take `points = [[3, 0, 5], [1, 4, 0], [2, 2, 6]]`. The first row gives `best = [3, 0, 5]`. For the second row, `fromLeft = [3, 2, 5]` and `fromRight = [3, 4, 5]`, so the new scores are `[4, 8, 5]`. For the third row, `fromLeft = [4, 8, 7]` and `fromRight = [7, 8, 5]`, so the scores are `[9, 10, 13]`. The answer is 13.
