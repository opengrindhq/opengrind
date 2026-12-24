Glasses are stacked in a triangle. Row `r`, counting from 0 at the top, has `r + 1` glasses, numbered 0 to `r` from left to right. Each glass holds one cup.

Glass `c` of row `r` stands above two glasses of the next row: glass `c` and glass `c + 1`. Once a glass is full, anything more that reaches it runs off, half into each of those two. What runs off the bottom row of the tower is lost.

<figure data-figure="question"></figure>

`poured` cups are poured into the top glass. Return how full glass `query_glass` of row `query_row` is when the liquid stops moving, from 0 (empty) to 1 (full). An answer within 0.00001 of the true value is accepted.

## Constraints

- `0 <= poured <= 10^9`
- `0 <= query_row <= 99`
- `0 <= query_glass <= query_row`
