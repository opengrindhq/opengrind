## Walk out from every one

For each cell holding a 1, walk out in each of the four directions, counting ones until the run breaks or the edge of the matrix is reached. Keep the largest count. Every line is found from its start, so this is correct.

A walk can run as far as the matrix is long. The worst case is a single row of 10,000 ones: the walks from its cells add up to about 5 × 10^7 steps. So the total is O(mn · max(m, n)) time. At these limits the walk can still pass, but it does much more work than it needs to. The walk needs no extra space: O(1).

## Run tables

Keep four tables the size of the matrix. The first holds, for each cell, the run of ones that ends there going across. The second goes down, the third goes down and to the right, and the fourth goes down and to the left.

Each entry is one more than the entry for the neighbour just before it in that direction, or just 1 when there is no such neighbour or it holds a 0. The cells are filled from the top row down, so every neighbour is already done. The answer is the largest value in any table.

On the first example, column 2 gives the down table the values 1, 2, 3 and then 0, because the cell below row 2 holds a zero. The diagonal from row 1, column 1 gives the down and right table the values 1, 2, 3 for rows 1 to 3. Both reach three, and nothing reaches four.

Each cell is handled once in each of the four tables: O(mn) time, and O(mn) space for the tables.
