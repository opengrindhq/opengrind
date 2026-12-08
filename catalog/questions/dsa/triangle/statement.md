Numbers are laid out in a triangle. The top row holds one number, and each row below it holds one more number than the row above.

Start at the top and walk down to the bottom row, taking exactly one number from each row. From a number, the next step goes to one of the two numbers that touch it in the row below: the one straight below it, or the one below and to its right.

Return the smallest total of the numbers you can collect on such a walk.

## Constraints

- `1 <= triangle.length <= 200`
- `triangle[i]` holds `i + 1` numbers, counting rows from 0 at the top
- `-10^4 <= triangle[i][j] <= 10^4`
