A map has `n` towns, numbered from `0` to `n - 1`. `matrix[i][j]` is the length of the one-way road from town `i` to town `j`, or `-1` when there is no such road. Road lengths are never negative. The diagonal entry `matrix[i][i]` may be any value in range and should be ignored, because a town is always 0 away from itself.

Find the length of the shortest trip from every town to every other town. Return an `n` by `n` table where entry `[i][j]` is the shortest length from town `i` to town `j`. The distance from a town to itself is 0. If no trip from `i` reaches `j`, the entry is `-1`.

## Constraints

- `1 <= n = matrix.length <= 100`
- `matrix[i].length = n` for every row
- `-1 <= matrix[i][j] <= 1000`
