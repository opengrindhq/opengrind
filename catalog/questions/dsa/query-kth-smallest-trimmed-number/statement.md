You get `nums`, a list of digit strings that all have the same length, and `queries`, a list of pairs `[k, trim]`. Each query is answered on its own, and no query changes `nums`.

For one query:

1. Cut every string down to its rightmost `trim` digits, dropping the digits on its left.
2. Find the `k`-th smallest of the cut strings, comparing them as numbers. Leading zeros do not change a value.
3. If two cut strings are equal, the one that comes first in `nums` is the smaller.

The answer to the query is the index in `nums` of the string that was found in step 2. Return one answer per query, in the same order as `queries`.

## Constraints

- `1 <= nums.length <= 100`
- `1 <= nums[i].length <= 100`
- every `nums[i]` has the same length
- each `nums[i]` holds only the digits `0` to `9`
- `1 <= queries.length <= 100`
- each `queries[i]` is `[k, trim]`
- `1 <= k <= nums.length`
- `1 <= trim <= nums[i].length`
