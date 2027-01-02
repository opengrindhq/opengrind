Given an integer `n`, build a pyramid of letters with `n` rows.

Counting from 1 at the top, row `i` holds the first `i` letters of the alphabet in capitals, starting at `A`. One space stands between neighbouring letters.

Every row is exactly `2 * n - 1` characters wide. The letters sit in the middle, with the same number of spaces on the left and on the right. The spaces on the right are part of the row too.

<figure data-figure="question"></figure>

Return the rows as a list of strings, top row first.

## Constraints

- `1 <= n <= 26`
