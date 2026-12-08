You get a square board with `n` rows and `n` columns, given as `n` strings. Each cell holds `E`, `S`, `X`, or a digit from `1` to `9`. The `E` cell is the top left corner, and the `S` cell is the bottom right corner.

You start on `S` and want to reach `E`. From any cell you may step up, left, or diagonally up and left, as long as the cell you step onto is not `X`. Every digit cell you step onto adds its value to your score. `E` and `S` add nothing.

Return a list of two numbers. The first is the highest score that any route from `S` to `E` can collect. The second is how many routes reach that score, modulo `10^9 + 7`. If no route reaches `E`, return `[0, 0]`.

## Constraints

- `2 <= board.length == board[i].length <= 100`
- Each cell is `E`, `S`, `X`, or a digit from `1` to `9`.
- `E` is always the top left cell and `S` is always the bottom right cell.
