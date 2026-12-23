A map has `n` towns, numbered from `0` to `n - 1`, joined by one-way roads. `matrix[i][j]` is the length of the road from town `i` to town `j`, or `-1` when there is no such road.

A trip follows one or more roads, and its length is the sum of theirs. Find the shortest trip between every pair of towns.

<figure data-figure="question"></figure>

Return an `n` by `n` table where entry `[i][j]` is the length of the shortest trip from town `i` to town `j`, or `-1` if no trip gets there. A town is always `0` away from itself, so ignore `matrix[i][i]`, which may hold any value in range.

## Constraints

- `1 <= n = matrix.length <= 100`
- `matrix[i].length = n` for every row
- `-1 <= matrix[i][j] <= 1000`
