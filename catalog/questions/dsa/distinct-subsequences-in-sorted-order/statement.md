You are given a string `s`. Delete zero or more of its characters and keep the rest in their order. What is left is a subsequence of `s`.

Return every distinct subsequence of `s`, including the empty string. Two subsequences that spell the same text count once.

<figure data-figure="question"></figure>

Return the list in ascending lexicographic order: compare two strings character by character. A string comes before any longer string that starts with it, so the empty string is first.

## Constraints

- `1 <= s.length <= 12`
- `s` contains only lowercase English letters and spaces. A space comes before every letter.
