## Count by size

A rectangle has a height `h` and a width `w`, where 1 <= h <= rows and 1 <= w <= cols. A block of that size fits in `rows - h + 1` places down the grid and `cols - w + 1` places across. Add up that product over every height and width. This is correct, but it visits every size, so it takes O(rows * cols) time and O(1) space. At 10,000 by 10,000 that is 10^8 steps, which is too slow for Python.

## Count the edges

A rectangle is fixed by its top and bottom edges and its left and right edges. A grid with `rows` rows has `rows + 1` horizontal edges, and a grid with `cols` columns has `cols + 1` vertical ones. Any two different horizontal edges, in order, give a top and a bottom. Any two vertical edges give a left and a right. Every choice of a horizontal pair and a vertical pair makes exactly one rectangle, so the answer is `(rows + 1) * rows / 2` times `(cols + 1) * cols / 2`. This takes O(1) time and O(1) space.

## Trying every edge pair

Looping over every top, bottom, left and right edge checks each rectangle once. That is O(rows^2 * cols^2) time, far too slow at the limits. It is useful only for checking the formula on small grids.

## Walk through a small grid

Take `rows` = 2 and `cols` = 5. Heights 1 and 2 give 2 + 1 = 3 places down. Widths 1 to 5 give 5 + 4 + 3 + 2 + 1 = 15 places across. Multiply: 3 times 15 = 45. The edge count agrees: 3 horizontal edges give 3 pairs, and 6 vertical edges give 15 pairs, so 3 times 15 = 45.
