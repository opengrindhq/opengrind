Picture `n` office blocks, labelled 0 through `n - 1`, each with a fixed number of staff. Some staff would like to switch to a different block.

The input `requests` lists those wishes. An entry `[from, to]` is one person who wants to go from block `from` to block `to`. An entry whose two ends match is a person who wants to stay where they are.

Every block is at capacity, so a set of wishes can only be honoured together if, for each block, the number of honoured wishes leaving it matches the number arriving at it.

Return the largest number of wishes that can be honoured together.

## Constraints

- `1 <= n <= 20`
- `1 <= requests.length <= 16`
- `requests[i].length == 2`
- `0 <= requests[i][0] < n` and `0 <= requests[i][1] < n`
