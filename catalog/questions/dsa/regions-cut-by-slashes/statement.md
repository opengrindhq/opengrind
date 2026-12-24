A square is made of `n` rows and `n` columns of cells. `grid` is a list of `n` strings, one for each row from the top. Each character is one cell, from left to right:

- `/` draws a line from the cell's top-right corner to its bottom-left corner.
- `\` draws a line from the cell's top-left corner to its bottom-right corner.
- A space draws nothing.

The lines cut the square into regions. Two points are in the same region when you can go from one to the other inside the square without crossing or touching a line. The border between two cells is not a line, so a region can spread over many cells. Two areas that meet only at a point on a line stay separate.

Return the number of regions.

The picture below shows the first example, with a tint for each region.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 30`
- Every row has exactly `n` characters.
- Each character is `/`, `\` or a space.
