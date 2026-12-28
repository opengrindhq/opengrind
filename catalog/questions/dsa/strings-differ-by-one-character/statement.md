You get a list of strings, all of the same length.

Decide whether two of them differ at exactly one position. Every other position must hold the same letter in both.

Return `true` if at least one such pair exists, and `false` otherwise.

<figure data-figure="question"></figure>

The list can hold the same string more than once. Two equal strings differ at no position, so they don't count as a pair.

## Constraints

- `2 <= strings.length <= 10^4`
- `1 <= strings[i].length <= 20`
- All strings have the same length.
- Each string uses only the lowercase letters `a` to `z`.
