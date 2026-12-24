A wall is built from rows of bricks, one row on top of another. `wall[i]` lists the brick widths of row `i`, from left to right. The widths can differ, but every row adds up to the same total.

Draw one straight vertical line from the top of the wall to the bottom. The line crosses a brick when it passes through the brick's inside. Where it runs exactly along the join between two neighbouring bricks of a row, it crosses no brick in that row.

The line may stand at any position inside the wall. It may not run along the wall's left or right side.

Return the fewest bricks that such a line can cross.

<figure data-figure="question"></figure>

## Constraints

- `1 <= wall.length <= 10^4`
- `1 <= wall[i].length`, and all the rows together hold at most `2 * 10^4` bricks
- `1 <= wall[i][j] <= 2^31 - 1`
- every row has the same total width, which can be more than `2^31 - 1`
