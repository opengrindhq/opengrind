There are `n` cities, numbered from `0` to `n - 1`. You are given a matrix `is_connected`. `is_connected[i][j]` is `1` when cities `i` and `j` are linked directly, and `0` when they are not. Links go both ways, and every city counts as linked to itself.

Two cities are in the same province when you can get from one to the other along links, passing through other cities if needed. A city with no link to another city is a province of its own.

Return the number of provinces.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 200`
- `is_connected.length == n` and every row has length `n`
- `is_connected[i][j]` is `0` or `1`
- `is_connected[i][i] == 1`
- `is_connected[i][j] == is_connected[j][i]`
