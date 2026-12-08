A square of unit cells, `n` rows by `n` columns, is drawn with three kinds of character in each cell: a forward slash `/`, a backslash `\`, or a space. A slash or a backslash draws one diagonal across its cell. A space draws nothing.

The drawn lines cut the square into regions. Two points belong to the same region when you can walk from one to the other without crossing a drawn line. A line can only be crossed where it is not drawn, so the open parts of neighbouring cells join up across the edges between them. Two areas that meet only at a single point, such as a corner where two lines touch, are not joined.

The input is a list of strings, one per row, read from the top row down. Each character in a string is one cell, read from left to right.

Return the number of regions.

## Constraints

- `1 <= n <= 30`, where `n` is the number of rows, and every row has exactly `n` characters.
- Each character is `/`, `\`, or a space.
