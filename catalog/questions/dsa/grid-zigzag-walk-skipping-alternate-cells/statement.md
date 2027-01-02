You get a grid of whole numbers. Every row has the same length. Walk through all its cells in a zigzag:

- Start at the top-left cell and move right along the first row.
- Drop straight down to the second row and move left along it.
- Keep switching: right along the 1st, 3rd, 5th row and so on, left along the rows between them.

Keep the 1st cell of the walk, skip the 2nd, keep the 3rd, and so on. The whole walk is one sequence: the count does not start again on a new row.

<figure data-figure="question"></figure>

Return the values of the cells you kept, in the order you kept them.

## Constraints

- `2 <= grid.length <= 50`
- `2 <= grid[i].length <= 50`
- `1 <= grid[i][j] <= 2500`
