## Scan the rows, keeping the best so far

Count the ones in the first row, and remember that row as the best so far. Then move down the grid. For each later row, count its ones. If it has strictly more than the best so far, it becomes the new best. Otherwise, keep the old one. When the scan ends, return the best row's number and its count.

The rule "strictly more" is what makes ties work. A tie keeps the earlier row, which is the smaller row number the problem asks for.

Walk through the first example, `mat = [[0, 0, 1, 1], [1, 1, 0, 0], [1, 0, 0, 0]]`.

| Row | Ones in the row | Best so far | Change? |
|---|---|---|---|
| 0 | 2 | row 0 with 2 | starts the best |
| 1 | 2 | row 0 with 2 | no, a tie keeps row 0 |
| 2 | 1 | row 0 with 2 | no |

The answer is `[0, 2]`.

Brute force is the same idea: every entry has to be read once, so the cost is the grid size. For a grid of 100 by 100 that is 10,000 reads, which is small. The complexity is O(m * n) time and O(1) space.
