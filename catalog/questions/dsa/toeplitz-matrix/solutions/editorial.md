## Compare every pair of cells on each diagonal

Group the cells by their diagonal. Each diagonal is the set of cells whose column minus row is the same number. Inside one group, compare every pair of values, and answer false at the first mismatch. This is correct, but the pairs add up. A diagonal of length L has about L squared pairs. With the largest grid, 20 by 20, the work is still small, but it is far more than the question needs. Time is O(m n min(m, n)), and space is O(m n) for the groups.

## Compare each cell with the one diagonally up and to its left

Every diagonal is a chain of cells, each one diagonally below and to the right of the one before. If every link in the chain matches its neighbour, the whole chain holds one value. So check each cell that has a cell diagonally up and to its left, and make sure the two are equal.

On the first example, `[[4, 7, 1], [8, 4, 7]]`, the cells that have an upper-left neighbour are the two in the second row and the second and third columns:

| Cell | Value | Upper-left neighbour | Value | Equal? |
|---|---|---|---|---|
| row 1, column 1 | 4 | row 0, column 0 | 4 | yes |
| row 1, column 2 | 7 | row 0, column 1 | 7 | yes |

Both pairs match, so the answer is true. In a 2 by 3 grid there are `(m - 1)(n - 1) = 2` such pairs.

Time is O(m n) and space is O(1), since only the grid itself is read.
