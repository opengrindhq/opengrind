A cake is a grid of `m` rows and `n` columns of equal squares. Cut it into `m * n` single squares.

There are `m - 1` lines between the rows. One cut along line `i` costs `horizontal_cut[i]`. There are `n - 1` lines between the columns. One cut along line `j` costs `vertical_cut[j]`.

<figure data-figure="question"></figure>

Each cut takes one piece and splits it in two, straight across, along a line that runs through that piece. If a line runs through several pieces, each piece needs its own cut, and each cut costs the full price of the line.

Return the least total cost to cut the whole cake into single squares.

## Constraints

- `1 <= m, n <= 10^5`
- `horizontal_cut` has `m - 1` values and `vertical_cut` has `n - 1` values. A list is empty when there is only one row or one column.
- `1 <= horizontal_cut[i], vertical_cut[j] <= 10^3`
- Prices can repeat.
- The answer can be larger than a 32-bit integer holds.
