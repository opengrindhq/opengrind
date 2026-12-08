Your input is a list of strings, `words`, and one more string, `target`.

A string is valid when it is a prefix of at least one string in `words`. Build `target` by joining valid strings end to end, so that the joined pieces spell `target` exactly. A piece may be used more than once.

Return the fewest pieces needed to build `target`, or `-1` if no set of pieces can build it.

## Constraints

- `1 <= words.length <= 100`
- `1 <= words[i].length <= 5 * 10^4`
- The total length of all strings in `words` is at most `10^5`.
- `1 <= target.length <= 5 * 10^4`
- `words[i]` and `target` consist only of lowercase English letters.
