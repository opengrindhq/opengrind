You are given two strings, `source` and `target`.

A subsequence of a string is what is left after deleting some of its letters, or none, and keeping the rest in order. For instance, `ace` is a subsequence of `abcde`, but `aec` is not.

Join subsequences of `source` end to end to spell `target` exactly. You may use the same subsequence more than once. Return the fewest subsequences needed, or `-1` if `target` can't be spelled this way.

<figure data-figure="question"></figure>

## Constraints

- `1 <= source.length, target.length <= 1000`
- `source` and `target` contain only lowercase English letters. Letters may repeat.
