You are given a list of rectangles. Each one is `[x1, y1, x2, y2]`, where `(x1, y1)` is its bottom-left corner and `(x2, y2)` is its top-right corner. The sides are parallel to the axes.

Return the total area covered by at least one rectangle. A part that several rectangles cover counts once.

<figure data-figure="question"></figure>

Rectangles may overlap, touch or stand apart, and the same one may be listed more than once. The area can be very large, so return it modulo `10^9 + 7`.

## Constraints

- `1 <= rectangles.length <= 200`
- `rectangles[i]` holds four integers, `[x1, y1, x2, y2]`
- `0 <= x1 < x2 <= 10^9`
- `0 <= y1 < y2 <= 10^9`
