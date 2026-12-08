A string `s` of lowercase English letters can be partitioned into consecutive blocks of identical characters.

Each block is represented by an inclusive interval `[start, end]`, where `start` and `end` are the 0-indexed first and last positions of the block in `s`.

A block is considered large if its length is `3` or more characters (that is, `end - start + 1 >= 3`).

Return a list of the intervals for all large blocks, ordered by their start index. Blocks never overlap, so no two intervals share a position. If no block is large, return an empty list.

## Constraints

- `1 <= len(s) <= 1000`
- `s` consists of lowercase English letters only
