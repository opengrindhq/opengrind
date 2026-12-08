Given an integer `n`, return a diamond of digits made of `2 * n - 1` lines.

The top line holds one digit. Each line below it holds two more digits than the line above it, until the middle line holds `2 * n - 1` digits. The lines after the middle mirror the lines before it, so the bottom line holds one digit again.

The digits count 1, 2, 3 and so on up to 9, then start again at 1. The digit at position `p` in a line, counting from 0, is `p % 9 + 1`.

Each line is centred on the middle column: put spaces on its left so its digits line up with the middle. Do not add trailing spaces.

Return the lines from top to bottom, one string per line.

## Constraints

- `1 <= n <= 500`
