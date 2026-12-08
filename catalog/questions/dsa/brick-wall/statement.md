A wall is built from rows of bricks, stacked one on top of another. Every brick is one unit tall. Within one row the bricks can have different widths, but every row adds up to the same total width. Row `i` is given as `wall[i]`, the list of its brick widths from left to right.

Draw one straight vertical line from the top of the wall to the bottom. The line crosses a brick when it passes through the brick's inside. Where the line runs exactly along the join between two bricks, it crosses neither of them.

The line may not run along the left or right side of the wall. That would cross no bricks at all, so it isn't allowed.

Return the fewest bricks that such a line can cross.

## Constraints

- `1 <= wall.length <= 10^4`
- `1 <= wall[i].length`, and the total number of bricks over all rows is at most `2 * 10^4`
- every row has the same total width
- `1 <= wall[i][j] <= 2^31 - 1`
