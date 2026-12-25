You are given a string `text` of uppercase letters.

A subsequence of `text` keeps some of its letters, in their order, and may skip any of the others.

Find the longest string that can be read as a subsequence of `text` twice, in two copies. At every position in that string, the two copies must take their letter from different indexes of `text`.

<figure data-figure="question"></figure>

Both copies may use the same index, as long as it is at different positions in them. For example, in `AAA` one copy can read `AA` from indexes 0 and 1, and the other from indexes 1 and 2.

Return the length of that string. If no letter appears twice in `text`, return `0`.

## Constraints

- `1 <= text.length <= 100`
- `text` contains only uppercase English letters.
