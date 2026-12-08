A cake is a grid of `m` rows and `n` columns of unit squares. Cut it until every piece is a single square.

Between consecutive rows there are `m - 1` horizontal lines. Line `i` costs `horizontal_cut[i]`. Between consecutive columns there are `n - 1` vertical lines, and line `j` costs `vertical_cut[j]`.

One operation picks a piece that is bigger than a single square, then cuts it along one of the lines that runs through that piece. The cut costs the price of that line and splits the piece in two. The same line can be used again on another piece, and each use costs its price again.

Return the minimum total cost to reduce the cake to single squares.

## Constraints

- `1 <= m, n <= 20`
- `horizontal_cut.length == m - 1`
- `vertical_cut.length == n - 1`
- `1 <= horizontal_cut[i], vertical_cut[j] <= 10^3`
