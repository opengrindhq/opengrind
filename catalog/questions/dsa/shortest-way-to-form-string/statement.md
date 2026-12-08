You are given two strings, `source` and `target`.

A subsequence of a string is what you get by deleting some of its letters (possibly none) and keeping the rest in their original order. For instance, `ace` can be made from `abcde`, but `aec` cannot.

Pick subsequences of `source` and join them end to end. You may use the same subsequence more than once. Return the fewest pieces whose joined letters spell out `target` exactly, or `-1` if no set of pieces can do it.

## Constraints

- `1 <= source.length, target.length <= 1000`
- `source` and `target` contain only lowercase English letters.
