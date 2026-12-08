## Search from each O

Pick any O cell and search every cell connected to it through O cells. If the search reaches a cell on the edge of the grid, the region can escape, so leave it. If the search never reaches the edge, the region is enclosed, so turn all its cells into X. Then move to the next O cell.

This is correct. But a large grid can hold tens of thousands of O cells, and each search can cover the whole grid again. That is O((mn)²) time, with O(mn) space for the search.

## Flood in from the border

Turn the problem around. Instead of asking about each region, ask which O cells can escape. Those are exactly the O cells connected to an O on the border. Start a search from every border O, and mark each cell it reaches with a temporary symbol. Every O that is still unmarked afterwards is enclosed, so it becomes X. The marked cells touch the edge, so they go back to O.

One search covers the whole grid: O(mn) time and O(mn) space for the stack. The first approach is slow on one shape in particular: a long snake of O cells that reaches the edge only at its far end. Every search along it walks most of the snake before it escapes.

Take the first example, a 4 by 5 grid:

```
O X X O X
X O O X X
O X O X O
X X X X X
```

The border O cells are at row 0 columns 0 and 3, row 2 column 0, and row 2 column 4. The search from those cells marks only themselves, because each has X on every neighbour that is inside the grid. The three O cells in the middle, at row 1 columns 1 and 2 and at row 2 column 2, are never marked. They become X, which gives:

```
O X X O X
X X X X X
O X X X O
X X X X X
```

The grid is changed in place and nothing is returned.
