You are given a triangle of integers. The top row holds one number, and each row below holds one more than the row above. The integers can be negative.

Walk from the top row to the bottom row, taking one number from each row. From a number, the next step goes to one of two numbers in the row below: the one straight below, or the one below and to its right. In other words, from position `j` you step to position `j` or `j + 1`.

Return the smallest total a walk can collect. A triangle with one row has one walk, so the answer is its only number.

<figure data-figure="question"></figure>

## Constraints

- `1 <= triangle.length <= 200`
- `triangle[i]` holds `i + 1` numbers, counting rows from 0 at the top
- `-10^4 <= triangle[i][j] <= 10^4`
