Glasses are stacked in a triangle. Row `r`, counting from 0 at the top, has `r + 1` glasses, numbered 0 to `r` from left to right. Each glass holds exactly one cup.

Pour `poured` cups into the top glass, which is row 0, glass 0. Whenever a glass is full, its extra liquid runs off and splits evenly between the two glasses directly below it, one on each side. A glass in the bottom row has nothing below it, so its extra is lost.

Return how full the glass at row `query_row`, glass `query_glass` is once all the pouring is done. Give a number from 0 to 1, where 1 means full. An answer within 0.00001 of the true value is accepted.

## Constraints

- `0 <= poured <= 10^9`
- `0 <= query_row <= 99`
- `0 <= query_glass <= query_row`
