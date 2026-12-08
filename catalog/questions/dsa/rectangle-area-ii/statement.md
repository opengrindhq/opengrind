Each rectangle is given as `[x1, y1, x2, y2]`. `(x1, y1)` is its bottom-left corner and `(x2, y2)` is its top-right corner. The sides run parallel to the axes. Rectangles may overlap, touch, or stand apart.

Find the area of the part of the plane that at least one rectangle covers. A square covered by several rectangles counts once.

Return that area modulo `10^9 + 7`.

## Constraints

- `1 <= rectangles.length <= 200`
- `rectangles[i]` holds exactly four numbers, `[x1, y1, x2, y2]`
- `0 <= x1 < x2 <= 10^9` and `0 <= y1 < y2 <= 10^9` for every rectangle
