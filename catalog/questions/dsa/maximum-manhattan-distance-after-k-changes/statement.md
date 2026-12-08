A walker starts at the origin of an infinite grid. The string `s` lists its moves in order, one character per move: `N` steps up, `S` steps down, `E` steps right, and `W` steps left.

The distance of a point from the origin is its Manhattan distance: the absolute value of its horizontal offset plus the absolute value of its vertical offset.

You may change at most `k` characters of `s`. A change replaces one move with any of the four directions. All changes are chosen before the walk starts.

Return the largest distance from the origin that the walker can be at, at any moment during the walk, over all choices of changes.

## Constraints

- `1 <= s.length <= 10^5`
- `0 <= k <= s.length`
- Each character of `s` is `N`, `S`, `E` or `W`.
