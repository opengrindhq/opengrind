## Only up and down steps cost

Sideways steps are free, so the cost of a route is the number of up and down steps it makes. Trying every route is correct, but there are far too many routes, so we want a search that always knows the cheapest cost to each cell.

## Cheapest first with a heap

Keep a heap of (cost, row, column) entries, starting with the top-left cell at cost 0. Pop the cheapest entry. For each usable neighbour that this route reaches more cheaply, record the new cost and push it. A cell's cost is final the first time it is popped. This is Dijkstra's method. It takes O(NM log(NM)) time and O(NM) space.

## Free steps to the front (optimal)

The costs are only 0 and 1, so a double-ended queue is enough and no heap is needed. A sideways step (cost 0) goes to the front. An up or down step (cost 1) goes to the back. The deque always holds cells in order of cost, so the first time a cell is popped its cost is final. A cell can be pushed a few times, but each push is constant work. This takes O(NM) time and O(NM) space.

If the start cell is blocked, return -1 before searching. If the destination is never reached, its cost stays unset and we return -1.

## Walk through the first example

The grid rows are 1 1 1, then 0 0 1, then 1 1 1. The destination is row 2, column 0.

- The start, row 0 column 0, has cost 0. Sideways steps reach row 0 columns 1 and 2, still cost 0.
- The step down from row 0 column 2 reaches row 1 column 2 at cost 1. The rest of row 1 is blocked.
- The step down from there reaches row 2 column 2 at cost 2.
- Sideways steps reach row 2 columns 1 and 0, still cost 2.

The answer is 2.
