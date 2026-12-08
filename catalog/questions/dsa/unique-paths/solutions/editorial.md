## Try every route

From each cell, try a move down and a move right, and add up the routes that reach the bottom-right cell. Every route is tried separately, so the same cells are counted again and again. Each cell can be reached by many routes, and the number of routes grows with the grid. Time is O(2^(m+n)).

## Table of route counts

Every cell has one route into it from the cell above and one from the cell to its left. The first row and first column each have exactly one route into every cell: straight across or straight down.

So fill the table row by row. Each cell is the count above it plus the count to its left. The answer is the bottom-right cell.

Walk through a grid of 4 rows and 2 columns:

| | Column 0 | Column 1 |
|---|---|---|
| Row 0 | 1 | 1 |
| Row 1 | 1 | 2 |
| Row 2 | 1 | 3 |
| Row 3 | 1 | 4 |

The answer is 4. Time is O(mn) and space is O(mn).

## Count the orders of moves

Every route makes m - 1 downs and n - 1 rights, in some order. Choosing which moves are downs gives the answer, so the count is a binomial coefficient with a total of m + n - 2 moves.

Compute it one factor at a time. After each step the running value is itself a whole number, so each division is exact. Only the smaller of the two sides needs to be counted, so the loop runs min(m, n) - 1 times.

For the 4 by 2 grid there are 4 moves in total, and 1 of them is a right. The loop gives 4.

Time is O(min(m, n)) and space is O(1). Intermediate products can pass 32 bits when the answer is near 2 * 10^9, so use a 64-bit type for them.
