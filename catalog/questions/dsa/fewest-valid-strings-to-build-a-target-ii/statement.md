You are given a list of strings, `words`, and a string, `target`.

A string is **valid** when it is a prefix of at least one word: the word's first letter, its first few letters, or the whole word. Join valid strings end to end so that they spell `target` exactly. The same valid string may be used more than once.

Return the fewest valid strings needed, or `-1` if `target` can't be built.

<figure data-figure="question"></figure>

## Constraints

- `1 <= words.length <= 100`
- `1 <= words[i].length <= 5 * 10^4`
- The total length of all strings in `words` is at most `10^5`.
- `1 <= target.length <= 5 * 10^4`
- `words[i]` and `target` consist only of lowercase English letters.
- The same word may appear in `words` more than once.
