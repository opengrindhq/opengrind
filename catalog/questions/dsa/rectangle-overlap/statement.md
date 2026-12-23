A rectangle is given as four integers, `[x1, y1, x2, y2]`. `(x1, y1)` is its bottom-left corner and `(x2, y2)` is its top-right corner. Its sides are parallel to the axes.

Two rectangles overlap when they share some area. Meeting only along an edge or at a corner is not an overlap. If one lies inside the other, they overlap.

<figure data-figure="question"></figure>

Given `rec1` and `rec2`, return `true` if they overlap, and `false` otherwise.

## Constraints

- `rec1.length == 4` and `rec2.length == 4`
- `-10^9 <= rec1[i], rec2[i] <= 10^9`
- Each rectangle has `x1 < x2` and `y1 < y2`.
