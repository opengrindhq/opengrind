You get `squares`, a list of squares whose sides are parallel to the axes. Each one is `[x, y, l]`: its bottom-left corner is at `(x, y)`, and its side is `l`.

Squares may overlap, touch or stand apart, and the same one may be listed more than once. A spot that several squares cover counts once.

<figure data-figure="question"></figure>

Draw a horizontal line at height `h`, so that the covered area below the line equals the covered area above it. Return the smallest such `h`.

An answer is accepted if it is within `10^-5` of the true value.

## Constraints

- `1 <= squares.length <= 5 * 10^4`
- Each `squares[i]` holds exactly three integers, `[x, y, l]`
- `0 <= x, y <= 10^9`
- `1 <= l <= 10^9`
- The sum of `l * l` over all squares is at most `10^15`
