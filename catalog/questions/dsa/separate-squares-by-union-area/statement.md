You get `squares`, a list of axis-aligned squares. Each `[x, y, l]` is a square whose bottom-left corner is at `(x, y)` and whose side is `l`. It covers the area from `x` to `x + l` across and from `y` to `y + l` up. Squares may overlap, and a spot covered by more than one square counts once.

Find the smallest height `h` such that a horizontal line at height `h` splits the covered area evenly: the covered area strictly below the line equals the covered area strictly above it.

An answer is accepted if it is within `10^-5` of the true value.

## Constraints

- `1 <= squares.length <= 5 * 10^4`
- Each `squares[i]` has exactly three integers, `[x, y, l]`
- `0 <= x, y <= 10^9`
- `1 <= l <= 10^9`
- The sum of `l * l` over all squares is at most `10^15`
