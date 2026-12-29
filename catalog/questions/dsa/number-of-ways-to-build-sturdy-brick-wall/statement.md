You are building a brick wall that is `height` rows tall and `width` units wide. Every brick is one row high and can't be turned. `bricks` lists the brick widths you can use, and you have as many bricks of each width as you need.

Bricks lie end to end and fill every row exactly. A joint is a place inside a row where two bricks meet. The two ends of a row are not joints.

A wall is sturdy when no joint lines up with a joint in the row directly above or below it.

<figure data-figure="question"></figure>

Return the number of different sturdy walls, modulo `10^9 + 7`. Two walls are different when some row has a different sequence of brick widths from left to right. If no row can be filled, the answer is 0.

## Constraints

- `1 <= height <= 100`
- `1 <= width <= 8`
- `1 <= bricks.length <= 8`
- `1 <= bricks[i] <= 8`
- All values in `bricks` are distinct.
