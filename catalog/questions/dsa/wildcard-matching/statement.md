You get a text `s` and a pattern `p`. The pattern can hold lowercase letters and two wildcards:

- `?` matches exactly one character, whichever it is.
- `*` matches any run of characters, even an empty one.

A letter in the pattern matches only that same letter.

Return `true` if the pattern matches the whole text, from its first character to its last. Otherwise return `false`. Matching only part of the text does not count.

<figure data-figure="question"></figure>

Either string can be empty. An empty pattern matches only an empty text.

## Constraints

- `0 <= s.length <= 2000`
- `0 <= p.length <= 2000`
- `s` holds only lowercase English letters.
- `p` holds only lowercase English letters, `?` and `*`.
