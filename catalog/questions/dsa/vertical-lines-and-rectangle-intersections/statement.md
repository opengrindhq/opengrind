There are `n` vertical lines on a flat plane. Each line runs forever up and down, and line `i` sits at x-position `lines[i]`. Two lines at the same x-position are still two separate lines.

There are also `m` rectangles with sides parallel to the axes. Rectangle `j` is given as `[x1, y1, x2, y2]`: its left side is at x-position `x1`, its right side at `x2`, its bottom at `y1` and its top at `y2`.

Count the intersection points. A line that passes through the inside of a rectangle crosses its top and bottom sides, which gives two points. A line that lies exactly on the left or right side of a rectangle gives no points, and a line outside the rectangle's x-range gives none.

Return the total number of points over all lines and all rectangles. The answer can be larger than a 32-bit integer.

## Constraints

- `1 <= lines.length <= 10^5`
- `1 <= rects.length <= 10^5`
- `-10^9 <= lines[i] <= 10^9`
- Each rectangle has four values, all between `-10^9` and `10^9`, with `x1 < x2` and `y1 < y2`.
