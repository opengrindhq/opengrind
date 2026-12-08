## Search from every empty cell

For each empty cell, run a breadth-first search over empty land. Each time the search meets a building for the first time, add its distance to a total and count it. If the count equals the number of buildings, the cell is a candidate. Keep the smallest total. This is correct, since the first meeting of a building is always its shortest distance. But there can be about 2,500 empty cells, each needing a search of about 2,500 cells, so it is too slow on a 50 by 50 grid.

## Straight-line distance

Sum the straight-line gaps from each empty cell to every building, and ignore walls. This is quick, but a wall can force a long walk, so the cell it picks may be wrong. Wrong.

## Reached by any building

Run one search from each building, as the best method does, but accept any cell that at least one building reached. A cell that only some buildings reach looks cheap, though it cannot serve them all. Wrong.

## One search from each building

Run a breadth-first search from each building through empty land. Every empty cell it reaches gets the distance added to its total and one added to its count. A cell reached in a breadth-first search gets its shortest distance from that building, because the search visits cells in order of distance.

Walk through the second example, `[[1, 0, 2, 0], [0, 0, 2, 0], [0, 0, 0, 1]]`. The top-left building reaches row 0 column 1 in 1 step, row 1 column 0 in 1, row 1 column 1 in 2, row 2 column 0 in 2, row 2 column 1 in 3 and row 2 column 2 in 4. The bottom-right building reaches row 2 column 2 in 1 step, row 2 column 1 in 2, row 1 column 1 in 3, row 2 column 0 in 3, row 1 column 0 in 4 and row 0 column 1 in 4. The two top-right cells are reached by the bottom-right building only, so they are not candidates. Each of the six cells reached by both buildings totals 5, for example row 1 column 1 with 2 + 3. The answer is 5.

The work is one search per building, each touching the grid once. With B buildings and mn cells, the time is O(B times mn), and the extra space for the totals and the search is O(mn).
