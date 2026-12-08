A board is cut by horizontal lines and vertical lines into unit squares. There are `n + 2` horizontal lines, numbered from `1` to `n + 2`, and `m + 2` vertical lines, numbered from `1` to `m + 2`. The first and last line in each direction always stay.

Only the lines listed in `h_bars` (horizontal) and `v_bars` (vertical) may be taken out. You may take out any of them, or none. Once some lines are gone, the unit squares next to each other join into holes: in each direction, a hole spans the space between two neighbouring lines that are left. Return the area of the largest hole that is a square.

## Constraints

- `1 <= n <= 10^9`
- `1 <= m <= 10^9`
- `1 <= h_bars.length <= 100`
- `2 <= h_bars[i] <= n + 1`
- `1 <= v_bars.length <= 100`
- `2 <= v_bars[i] <= m + 1`
- The values in `h_bars` are distinct, and so are the values in `v_bars`.
