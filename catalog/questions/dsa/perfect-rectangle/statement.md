You are given a list `rectangles`, where `rectangles[i] = [x1, y1, x2, y2]` describes one axis-aligned rectangle. Its bottom-left point is `(x1, y1)` and its top-right point is `(x2, y2)`.

Decide whether the rectangles, taken together, fill one rectangular region exactly. Every unit cell inside that region must be covered by exactly one rectangle, and no rectangle may cover space outside the region. Rectangles may touch along their edges.

Return `true` if they fill a rectangle exactly, and `false` otherwise.

## Constraints

- `1 <= rectangles.length <= 2 * 10^4`
- `rectangles[i].length == 4`
- `-10^5 <= x1 < x2 <= 10^5`
- `-10^5 <= y1 < y2 <= 10^5`
