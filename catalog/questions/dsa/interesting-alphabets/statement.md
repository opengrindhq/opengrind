Given an integer `n`, build a staircase of capital letters with `n` rows.

The top row is one letter: the `n`-th letter of the alphabet, counting A as the first. Each row below has one more letter on its left, the one that comes just before in the alphabet. So every row ends at the `n`-th letter, and the last row is the first `n` letters, starting at A.

<figure data-figure="question"></figure>

Return the rows as a list of strings, shortest first, with no spaces in them. If `n` is 0, return an empty list.

## Constraints

- `0 <= n <= 26`
