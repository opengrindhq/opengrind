You are given a list `rectangles`. Each `rectangles[i] = [x1, y1, x2, y2]` is one rectangle with upright and level sides. Its bottom-left corner is `(x1, y1)` and its top-right corner is `(x2, y2)`.

Return `true` if the rectangles together fill one larger rectangle exactly, with no gap and no overlap. Otherwise return `false`.

Rectangles may touch along their sides. The same rectangle may appear more than once in the list, and then its copies overlap. A single rectangle fills itself.

<figure data-figure="question"></figure>

## Constraints

- `1 <= rectangles.length <= 2 * 10^4`
- `rectangles[i].length == 4`
- `-10^5 <= x1 < x2 <= 10^5`
- `-10^5 <= y1 < y2 <= 10^5`
- All coordinates are integers.
