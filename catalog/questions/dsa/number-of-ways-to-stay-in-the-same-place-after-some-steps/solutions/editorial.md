## Try every sequence of moves

At each step the pointer can go left, go right or stay. Following every sequence of moves and counting the ones that end on cell 0 inside the row is correct. But the number of sequences triples with each step, so 500 steps is hopeless: O(3^steps) time, O(steps) space for the recursion.

## Count every cell of the row at each step

Walks that stand on the same cell after the same number of steps can be counted together. Keep one count per cell. At each step, every count moves to the cells it can reach: the same cell (stay), one to the left, and one to the right, staying inside the row. The answer is the count on cell 0 at the end.

This takes O(steps · arr_len) time. With a row of a million cells, that is far too much.

## Count only the cells the pointer can return from

A cell that is `d` steps from cell 0 needs `d` steps to get there and `d` steps to come back, so it is only useful when `2d <= steps`. That means the reach never needs to go past `steps // 2`. Keep only the cells from 0 to `steps // 2`, and never more than `arr_len` of them. The counts on cell 0 are unchanged, because every walk that reaches a dropped cell can never return.

Walk through `steps = 4` in a row of three cells, where the counts are listed for cells 0, 1 and 2:

- Start: `[1, 0, 0]`.
- Step 1: `[1, 1, 0]`.
- Step 2: `[2, 2, 1]`.
- Step 3: `[4, 5, 3]`.
- Step 4: cell 0 gets 4 + 5 = 9.

The answer is 9. The work is O(steps · min(steps, arr_len)) time, and the space is O(min(steps, arr_len)).
