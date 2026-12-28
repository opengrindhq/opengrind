A grid has `height` rows and `width` columns, numbered from 0. A squirrel stands on one cell, a tree stands on another, and some cells hold one nut each.

The squirrel moves one step at a time: up, down, left or right. No cell is blocked. It must bring every nut to the tree, and it can carry only one nut at a time.

It walks from its own cell to the first nut and carries that nut to the tree. For every other nut, it walks from the tree to the nut and carries it back. It may collect the nuts in any order.

Return the fewest moves the squirrel needs to bring all the nuts to the tree.

<figure data-figure="question"></figure>

## Constraints

- `1 <= height <= 100` and `1 <= width <= 100`
- `1 <= nuts.length <= 5000`
- `squirrel` and `tree` are cells `[row, column]` inside the grid, and they are different cells
- Each nut is a cell `[row, column]` inside the grid, no two nuts share a cell, and no nut is on the tree
- The squirrel may start on a nut
