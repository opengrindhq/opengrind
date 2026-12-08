Two strings are given: `source` has length `n`, and `pattern` can be read from `source` by dropping some of its characters while keeping their order. You are also given a list `target_indices` of distinct indexes into `source`, sorted in ascending order.

One removal deletes the character at an index in `target_indices`. It is allowed only when `pattern` can still be read from what is left of `source`. The other characters keep their original indexes: after the character at index 2 is deleted, the character at index 3 is still at index 3.

Return the largest number of removals you can make, one after another.

## Constraints

- `1 <= n <= 3 * 10^3`, where `n` is the length of `source`
- `1 <= pattern.length <= n`
- `1 <= target_indices.length <= n`
- `target_indices` is sorted in ascending order and holds distinct values from 0 to `n - 1`
- `pattern` can be read from `source` in order
- `source` and `pattern` contain only lowercase English letters
