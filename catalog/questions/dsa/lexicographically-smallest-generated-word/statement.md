You are given two strings. `str1` has length `n` and uses only the letters `T` and `F`. `str2` has length `m` and uses lowercase letters.

Each letter of `str1` is a clue about a word of length `n + m - 1`. The clue at index `i` looks at the `m` letters of the word that start at index `i`:

- if `str1[i]` is `T`, they must spell `str2` exactly;
- if `str1[i]` is `F`, they must not spell `str2`.

The picture shows the fourth example, with one line for each clue.

<figure data-figure="question"></figure>

Return the smallest word in dictionary order that obeys every clue. The word uses lowercase letters only. If no word obeys them all, return an empty string.

## Constraints

- `1 <= n <= 10^4`, and `str1` has only `T` and `F`
- `1 <= m <= 500`, and `str2` has only lowercase English letters
