Each square has its sides parallel to the axes. Square `i` is given as `[x, y, l]`: its bottom-left corner is at the point `(x, y)`, and each of its sides has length `l`.

Draw a horizontal line at height `h`. Some squares lie wholly above it, some lie wholly below it, and a square the line cuts through has part of its area on each side.

Find the lowest height `h` at which the total area above the line equals the total area below it.

Squares may overlap. Where two squares overlap, that shared area counts once for each square.

Return `h`. Any answer within `10^-5` of the correct value is accepted.

## Constraints

- `1 <= squares.length <= 5 * 10^4`
- Each `squares[i]` holds exactly three values, `[x, y, l]`
- `0 <= x, y <= 10^9`
- `1 <= l <= 10^9`
- The sum of the areas of all the squares is at most `10^12`
