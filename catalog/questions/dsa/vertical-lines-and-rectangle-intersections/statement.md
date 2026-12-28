You are given `n` vertical lines and `m` rectangles on a plane.

- `lines[i]` is the x-position of line `i`. A line runs forever up and down. Two lines may share an x-position, and they still count as two lines.
- `rects[j]` is `[x1, y1, x2, y2]`. The left side is at `x1`, the right side at `x2`, the bottom at `y1` and the top at `y2`. Rectangles may overlap or repeat, and each one counts on its own.

Count the intersection points between each line and each rectangle:

- A line strictly between the left and right sides crosses the bottom and the top. That gives 2 points.
- A line exactly on the left or right side gives 0 points.
- A line outside the rectangle gives 0 points.

<figure data-figure="question"></figure>

Return the total over every line and every rectangle. It may not fit in a 32-bit integer.

## Constraints

- `1 <= lines.length <= 10^5`
- `1 <= rects.length <= 10^5`
- `-10^9 <= lines[i] <= 10^9`
- `-10^9 <= x1 < x2 <= 10^9`
- `-10^9 <= y1 < y2 <= 10^9`
- All values are integers.
