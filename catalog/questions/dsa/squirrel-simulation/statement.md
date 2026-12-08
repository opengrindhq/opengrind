A grid has `height` rows and `width` columns, numbered from 0. A squirrel stands on one cell and a tree stands on another. Some cells each hold one nut.

The squirrel moves one step at a time, up, down, left or right. It must collect every nut and carry each one to the tree. It starts on its own cell and walks to the nut it collects first, then carries that nut to the tree. For every other nut, it walks from the tree to that nut and carries it back to the tree.

Return the fewest moves the squirrel needs to collect and deliver all the nuts.

## Constraints

- `1 <= height <= 100` and `1 <= width <= 100`
- `1 <= nuts.length <= 5000`
- `squirrel` and `tree` are cells `[row, column]` inside the grid, and they are different cells
- Each nut is a cell `[row, column]` inside the grid, no two nuts share a cell, and no nut is on the tree
- The squirrel may start on a nut
