You are given two rectangles on a flat plane. Their sides are parallel to the axes. Each rectangle is given by its bottom-left corner and its top-right corner, so the first rectangle is `(ax1, ay1)` to `(ax2, ay2)` and the second is `(bx1, by1)` to `(bx2, by2)`.

Return the size of the region covered by at least one of the two rectangles. A part of the plane covered by both rectangles counts once.

A rectangle whose corners coincide has area zero. Rectangles that only touch along an edge or at a corner share no area.

## Constraints

- `-10^4 <= ax1 <= ax2 <= 10^4`
- `-10^4 <= ay1 <= ay2 <= 10^4`
- `-10^4 <= bx1 <= bx2 <= 10^4`
- `-10^4 <= by1 <= by2 <= 10^4`
