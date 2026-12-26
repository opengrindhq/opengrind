There are `n` gardens, numbered from 1 to `n`. Each entry `paths[i] = [x, y]` is a path that joins gardens `x` and `y`. No garden is on more than three paths.

Plant one flower type in every garden. There are four types, numbered 1 to 4. Two gardens joined by a path must get different types.

<figure data-figure="question"></figure>

Return an array `answer` of length `n`, where `answer[i]` is the type planted in garden `i + 1`. A valid planting always exists. If there are several, return any of them.

## Constraints

- `1 <= n <= 10^4`
- `0 <= paths.length <= 2 * 10^4`
- `paths[i].length == 2`
- `1 <= paths[i][0], paths[i][1] <= n`
- `paths[i][0] != paths[i][1]`
- Each garden is on at most three paths.
