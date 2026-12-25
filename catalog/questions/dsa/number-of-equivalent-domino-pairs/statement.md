You are given a list of dominoes. Each domino is written `[a, b]`, two numbers from 1 to 9.

A domino can be turned around, so `[a, b]` matches both `[a, b]` and `[b, a]`. It matches nothing else.

<figure data-figure="question"></figure>

Return how many pairs of positions `(i, j)`, with `i < j`, hold matching dominoes. The two dominoes don't have to be next to each other, and one domino can be in many pairs. If nothing matches, return 0.

## Constraints

- `1 <= dominoes.length <= 40,000`
- `dominoes[i].length == 2`
- `1 <= dominoes[i][j] <= 9`
