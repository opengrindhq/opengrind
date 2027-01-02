A board is cut by horizontal and vertical lines into unit squares. There are `n + 2` horizontal lines, numbered from `1` to `n + 2`, and `m + 2` vertical lines, numbered from `1` to `m + 2`.

You may take out any of the lines listed in `h_bars` (horizontal) and `v_bars` (vertical), or none of them. Every other line stays. The lists can be in any order, and never hold the first or last line of a direction.

Taking out a line joins the cells on its two sides. A hole is the space between two neighbouring horizontal lines that are left and two neighbouring vertical lines that are left.

Return the area of the largest hole that is a square.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 10^9`
- `1 <= m <= 10^9`
- `1 <= h_bars.length <= 100`
- `2 <= h_bars[i] <= n + 1`
- `1 <= v_bars.length <= 100`
- `2 <= v_bars[i] <= m + 1`
- The values in `h_bars` are distinct, and so are the values in `v_bars`.
