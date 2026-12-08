You get a grid of whole numbers. Walk the grid in a zigzag. Start at the top-left cell and move right along the first row. Then drop to the second row and move left along it. Keep alternating: move right along odd-numbered rows and left along even-numbered rows, until every row has been walked.

While you walk, skip every other cell. Keep the 1st, 3rd, 5th and so on cell you pass, and skip the 2nd, 4th and so on. Count the walk as one continuous sequence, even across row changes.

Return the values of the cells you kept, in the order you kept them.

## Constraints

- `2 <= grid.length <= 50`
- `2 <= grid[i].length <= 50`
- `1 <= grid[i][j] <= 2500`
