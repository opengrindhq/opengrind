You are given a string `s` of lowercase English letters. Count the substrings of `s` that are **special palindromes**.

A substring is a stretch of neighbouring letters. It is a special palindrome when it has at least 2 letters and one of these holds:

- All its letters are the same, such as `aa` or `aaa`.
- Its length is odd, and all its letters are the same except the one in the exact middle, such as `aba` or `aabaa`.

So `cdc` counts, but `cdcc` doesn't. Substrings at different positions count separately, even when they read the same.

<figure data-figure="question"></figure>

Return how many there are, or 0 if there are none.

## Constraints

- `1 <= s.length <= 10000`
- `s` contains only lowercase English letters
