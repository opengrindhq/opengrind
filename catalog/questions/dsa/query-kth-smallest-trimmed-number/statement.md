You get `nums`, a list of digit strings that all have the same length, and `queries`, a list of pairs `[k, trim]`.

Answer each query on its own, starting from the original strings:

1. Cut every string down to its rightmost `trim` digits.
2. Put the cut strings in order as numbers, smallest first. Leading zeros do not change a value.
3. If two cut strings are equal, the one with the lower index in `nums` comes first.
4. The answer is the index in `nums` of the `k`-th one, counting from 1.

<figure data-figure="question"></figure>

Return the answers as a list, in the same order as `queries`. Indices in `nums` count from 0.

## Constraints

- `1 <= nums.length <= 100`
- `1 <= nums[i].length <= 100`
- every `nums[i]` has the same length
- each `nums[i]` holds only the digits `0` to `9`
- `1 <= queries.length <= 100`
- each `queries[i]` is `[k, trim]`
- `1 <= k <= nums.length`
- `1 <= trim <= nums[i].length`
