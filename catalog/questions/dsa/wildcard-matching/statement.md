You get a text `s` and a pattern `p`. The pattern is made of lowercase letters and two wildcards:

- `?` stands for exactly one character, whatever that character is.
- `*` stands for any run of characters, and that run may be empty.

Decide whether the pattern covers the whole text, from its first character to its last. Return `true` if it does, and `false` otherwise. A pattern that matches only part of the text does not count.

## Constraints

- `0 <= s.length <= 2000`
- `0 <= p.length <= 2000`
- `s` holds only lowercase English letters.
- `p` holds only lowercase English letters, `?` and `*`.
