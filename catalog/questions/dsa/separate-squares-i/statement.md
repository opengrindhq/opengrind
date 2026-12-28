You are given some squares on a plane, with sides parallel to the axes. Square `i` is `[x, y, l]`: its bottom-left corner is at `(x, y)`, and its sides have length `l`.

Draw a horizontal line at height `h`. If the line cuts through a square, part of that square's area is above the line and part is below it.

Return the lowest `h` at which the total area above the line equals the total area below it.

Squares may overlap, and the same square may appear more than once. Every square counts in full, so an area that two squares share counts twice.

<figure data-figure="question"></figure>

The answer may not be a whole number. Any answer within `10^-5` of the correct one is accepted.

## Constraints

- `1 <= squares.length <= 5 * 10^4`
- Each `squares[i]` holds exactly three integers, `[x, y, l]`
- `0 <= x, y <= 10^9`
- `1 <= l <= 10^9`
- The areas of all the squares add up to at most `10^12`
