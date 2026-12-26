You are given two rectangles on a plane. Their sides are parallel to the axes. The first has its bottom-left corner at `(ax1, ay1)` and its top-right corner at `(ax2, ay2)`. The second runs from `(bx1, by1)` to `(bx2, by2)` in the same way.

<figure data-figure="question"></figure>

Return the total area covered by the two rectangles together. A part covered by both counts once.

A rectangle can have zero width or zero height, and then its area is zero. Rectangles that only touch along an edge or at a corner share no area.

## Constraints

- `-10^4 <= ax1 <= ax2 <= 10^4`
- `-10^4 <= ay1 <= ay2 <= 10^4`
- `-10^4 <= bx1 <= bx2 <= 10^4`
- `-10^4 <= by1 <= by2 <= 10^4`
