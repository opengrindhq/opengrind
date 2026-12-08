You have a cake shaped like a grid with `m` rows and `n` columns. You want to cut it into `m * n` single squares.

Between the rows there are `m - 1` horizontal lines, and between the columns there are `n - 1` vertical lines. Cutting along horizontal line `i` costs `horizontal_cut[i]`. Cutting along vertical line `j` costs `vertical_cut[j]`.

A cut goes straight across one piece of cake, along a line that runs through that piece, and splits the piece in two. Every time a cut is made it costs the price of its line. A line can be cut again later, once on each piece it still runs through.

Return the least total cost to cut the whole cake into single squares.

## Constraints

- `1 <= m, n <= 10^5`
- `horizontal_cut` has `m - 1` values, and `vertical_cut` has `n - 1` values.
- `1 <= horizontal_cut[i], vertical_cut[j] <= 10^3`
