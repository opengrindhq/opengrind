A chessboard has eight columns, `a` to `h` from left to right, and eight rows, `1` to `8` from bottom to top. Every square is dark or light. Two squares that share a side never have the same color, and the corner square `a1` is dark.

You get the names of two squares, `coordinate1` and `coordinate2`. A name is the column letter, then the row number, such as `e4`. Both names may be the same square.

Return `true` when the two squares have the same color, and `false` when they don't.

<figure data-figure="question"></figure>

## Constraints

- `coordinate1.length == 2` and `coordinate2.length == 2`
- `coordinate1[0]` and `coordinate2[0]` are lowercase letters from `a` to `h`
- `coordinate1[1]` and `coordinate2[1]` are digits from `1` to `8`
