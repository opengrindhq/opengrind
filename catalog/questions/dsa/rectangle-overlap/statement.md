Each rectangle lies flat on the plane, with its edges parallel to the axes. It is given as `[x1, y1, x2, y2]`: `(x1, y1)` is its bottom-left corner and `(x2, y2)` is its top-right corner.

Two rectangles count as overlapping when they share some region with positive area. If they only meet along an edge or at a single corner, they do not overlap.

Given `rec1` and `rec2`, return `true` if they overlap, and `false` otherwise.

## Constraints

- `rec1.length == 4` and `rec2.length == 4`
- `-10^9 <= rec1[i], rec2[i] <= 10^9`
- Each rectangle has `x1 < x2` and `y1 < y2`, so it has a non-zero area.
