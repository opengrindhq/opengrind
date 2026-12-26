A square board is `n` units wide and `n` units tall. Its bottom-left corner is at `(0, 0)`.

`rectangles` lists the blocks on the board. Block `i` is `[x1, y1, x2, y2]`: its bottom-left corner is `(x1, y1)` and its top-right corner is `(x2, y2)`. No two blocks overlap, but they may touch. The blocks come in no particular order.

<figure data-figure="question"></figure>

Draw two straight lines across the whole board, either both horizontal or both vertical. Each line sits at a whole-number height, or a whole-number distance from the left. The two lines split the board into three parts.

The lines are valid only if every part holds at least one block and no line cuts through a block. A line may run along a block's edge.

Return `true` if such a pair of lines exists, and `false` otherwise.

## Constraints

- `3 <= n <= 10^9`
- `3 <= rectangles.length <= 10^5`
- `0 <= x1 < x2 <= n` and `0 <= y1 < y2 <= n` for every block
- No two blocks overlap
