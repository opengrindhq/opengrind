You are given a `pattern` and a sentence `s`. Decide whether `s` follows `pattern`.

Following means a full match. Each letter in `pattern` must stand for exactly one word in `s`, and each word in `s` must be stood for by exactly one letter. Two different letters can never stand for the same word, and one letter can never stand for two different words.

Words in `s` are separated by single spaces. The number of words must equal the length of `pattern`, so a pattern and a sentence of different sizes never match.

Return `true` if `s` follows `pattern`, and `false` otherwise.

## Constraints

- `1 <= pattern.length <= 300`
- `pattern` contains only lowercase English letters.
- `1 <= s.length <= 3000`
- `s` contains only lowercase English letters and single spaces, with no leading or trailing space.
