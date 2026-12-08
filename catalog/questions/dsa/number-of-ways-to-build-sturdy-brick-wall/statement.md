You are building a brick wall that is `height` rows tall and `width` units wide. Every brick is one row high and cannot be rotated. You have an unlimited supply of bricks of each width listed in `bricks`.

Every row must be filled completely by bricks placed end to end, with nothing left empty. A joint is a place inside a row where two bricks meet. The two ends of a row are not joints.

A wall is sturdy only if, for every pair of adjacent rows, no joint in one row lines up with a joint in the other row.

Count the sturdy walls that can be built. Two walls are different when some row has a different left-to-right sequence of brick widths. Bricks of the same width are interchangeable. Return that count modulo `10^9 + 7`.

## Constraints

- `1 <= height <= 100`
- `1 <= width <= 8`
- `1 <= bricks.length <= 8`
- `1 <= bricks[i] <= 8`
- All values in `bricks` are distinct.
