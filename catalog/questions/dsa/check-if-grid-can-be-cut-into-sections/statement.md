A square board is `n` units wide and `n` units tall. Its origin is the bottom-left corner.

`rectangles` lists solid blocks on the board. Block `i` is `[x1, y1, x2, y2]`: its bottom-left corner is `(x1, y1)` and its top-right corner is `(x2, y2)`. No two blocks overlap. A block that only touches a line, along an edge, does not count as crossing it.

You may draw either two horizontal lines or two vertical lines across the board. Each line must go across the whole board at a whole-number height, or at a whole-number position from the left. The two lines split the board into three parts. The lines are valid only if every part holds at least one block, and no block is crossed by a line.

Return `true` if such a pair of lines exists, and `false` otherwise.

## Constraints

- `3 <= n <= 10^9`
- `3 <= rectangles.length <= 10^5`
- `0 <= x1 < x2 <= n` and `0 <= y1 < y2 <= n` for every block
- No two blocks overlap
