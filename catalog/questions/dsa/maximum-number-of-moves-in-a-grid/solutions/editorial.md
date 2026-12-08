## Try every walk

Start in each first-column cell and follow every allowed step to the right, keeping the longest walk found. This is correct. But a cell in a column is reached by many different walks, and each one repeats the work below that cell. Each cell can step to three cells in the next column, so the number of walks can grow very fast with the number of columns.

## Fill a table one column at a time

Work from the last column back to the first. Give each cell a best count: the most steps you can make from it. A cell in the last column has a best count of 0. For any other cell, look at the three cells it can step to in the next column. Those that are strictly bigger are allowed, and the best count is one more than the largest best count among them. If none is bigger, the count is 0. The answer is the largest best count in the first column.

Each cell is handled once, with three checks, so the time is O(mn). The table only needs the next column at each step, so the space is O(m).

Walk through `[[1, 2, 3], [6, 5, 4]]`. The last column is all zeros. In the middle column, the 2 can step to the 3 and the 4, both bigger, so its count is 1. The 5 has no bigger cell next to it, so its count is 0. In the first column, the 1 can step to the 2, which gives 2 steps, or to the 5, which gives 1 step. Its best count is 2. The 6 has nothing bigger in the middle column, so the answer is 2.
