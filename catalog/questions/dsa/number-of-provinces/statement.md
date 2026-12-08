There are `n` cities, numbered from 0 to `n - 1`. Two cities are linked directly when `is_connected[i][j]` is `1`, and not linked when it is `0`. Cities that are linked, either directly or through other cities, are in the same province.

A province is a group of cities that are linked to each other and have no link to any city outside the group.

Return the number of provinces.

## Constraints

- `1 <= n <= 200`
- `is_connected.length == n` and every row has length `n`
- `is_connected[i][j]` is `0` or `1`
- `is_connected[i][i] == 1`
- `is_connected[i][j] == is_connected[j][i]`
