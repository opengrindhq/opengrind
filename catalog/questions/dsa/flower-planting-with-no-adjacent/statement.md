There are `n` gardens, numbered from 1 to `n`. A list of paths joins pairs of gardens: `paths[i] = [x, y]` means that gardens `x` and `y` are joined, and they are different gardens. Every garden is joined to at most three other gardens.

Plant one of four flower types, numbered 1 to 4, in every garden, so that any two gardens joined by a path have different flower types. Gardens with no path between them may share a type.

Return an array `answer` of length `n`, where `answer[i]` is the flower type planted in garden `i + 1`. Any valid planting is accepted. A valid planting always exists under these limits.

## Constraints

- `1 <= n <= 10^4`
- `0 <= paths.length <= 2 * 10^4`
- `paths[i].length == 2`
- `1 <= paths[i][0], paths[i][1] <= n`
- `paths[i][0] != paths[i][1]`
- Each garden is on at most three paths.
