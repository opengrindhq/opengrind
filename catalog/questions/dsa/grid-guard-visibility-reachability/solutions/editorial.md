## Every cell looks for a guard

The grid doesn't say which cells are safe. An empty cell looks the same whether a guard sees it or not. So there are two jobs: find the safe cells, then see whether they join a corner to the target.

Sight works both ways along a line. If a guard sees a cell, then the cell can look back and find the guard. So let each empty cell look down, up, right and left. Each look goes on until a block, a guard or the edge stops it. The cell is safe when no look ends at a guard.

The picture below does this on the second example, where T is the target. Watch the cells turn red or green.

<figure data-figure="cell-by-cell"></figure>

Here the target turns out to be unsafe, so the answer is `false` at once. When it is safe, the second job walks over the green cells from every safe corner. The next part shows that walk, and it is the same in both solutions.

This is correct, but slow. In an open grid of 300 rows and 300 columns, each of 90,000 cells may look along about 600 others. That is up to 54 million cells looked at. The time is O(n × m × (n + m)) for n rows and m columns. The space is O(n × m).

Most of that work is repeated. Cells on the same line walk over each other to find the same guard.

## Mark the sight lines, then search from safe corners

Turn it round and start from the guards. One walk along a guard's view finds every cell it sees in that direction, so nobody has to ask again. The picture below follows two guards on the fourth example. Watch what the block in the bottom row does for the corner behind it.

<figure data-figure="views"></figure>

Every empty cell that was never marked is safe. Now we need to know which of them the walker can reach.

We can't tell which corner leads to the target, so start from all the safe ones together. Put them in a queue, a line where the first cell in is the first out. Take the front cell and add each safe neighbour that is new. This is a breadth-first search with several starting cells.

<figure data-figure="walk-in"></figure>

Two of the three corners are dead ends here. The third is the corner behind the block, and it leads to the target. Two safe cells, at row 0, column 2 and row 2, column 0, are never reached. Being safe is not enough.

### Why it's correct

Marking copies the rule exactly. Each view runs until the first block, guard or edge, so a cell is marked only when some guard sees it.

The search adds a cell only from a safe cell beside it, so the walker can really stand on every cell it adds. It also looks round every cell it reaches. So if the queue runs out first, no safe steps lead to the target, and the answer is `false`.

Blocks and corners are where near misses go wrong:

- **Looking past a block** marks too much. In `[[0, 0, 1, 0, 2, 0]]` with the target in the first cell, the block protects that corner. The answer is `true`.
- **Looking only right and down** marks too little. In `[[0, 0, 2]]` the guard sees the first cell, on its left. The answer is `false`.
- **Entering at a corner without checking it** lets the walker in through a block. In the third example all four corners are blocks, so the answer is `false`.

### Cost

A view stops at the next guard. So in any one direction, a cell is walked by one guard at most, the nearest. That makes four visits a cell at most, or 360,000 for the largest grid.

The search takes each safe cell off the queue once and checks its four neighbours. Together the time is O(n × m). The list of guards, the marks, the visited cells and the queue take O(n × m) space.
