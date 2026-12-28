A square board has `n` rows and `n` columns of equal square cells. Count the rectangles on it whose height and width are different, so squares don't count.

A rectangle fills one or more whole cells, and its sides follow the lines of the board. Its height and width are counted in cells.

Two rectangles are different if they cover different cells. So the same shape in two places counts twice, and so does a shape turned on its side.

The count can be very large, so return it modulo `1000000007`: the remainder after dividing it by that number.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 5 * 10^4`
