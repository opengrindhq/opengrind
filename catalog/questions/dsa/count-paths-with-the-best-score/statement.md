You get a square board as `n` strings of `n` characters. `E` is in the top left corner and `S` is in the bottom right corner. Every other cell is a digit from `1` to `9` or an `X`.

You start on `S` and want to reach `E`. Each move goes one cell up, left, or diagonally up and left. You can't step onto an `X`. Each digit you step onto is added to your score.

<figure data-figure="question"></figure>

Return a list of two integers:

- the highest score any route from `S` to `E` can collect;
- the number of routes that collect it, modulo `10^9 + 7`.

If no route reaches `E`, return `[0, 0]`.

## Constraints

- `2 <= board.length == board[i].length <= 100`
- `E` and `S` each appear once, in their own corners.
- Every other cell is `X` or a digit from `1` to `9`.
