A string `s` is made of lowercase letters and digits. Letters sit at the even indices (0, 2, 4, ...) and digits at the odd indices (1, 3, 5, ...), so every digit follows a letter. The string can end in a letter with no digit after it; that letter stays as it is.

Replace each digit with the letter that many places after the letter just before it. For example, `'a'` followed by `5` becomes `'f'`, and `'x'` followed by `0` stays `'x'`.

Return the string after every digit has been replaced.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 100`
- `s` is made of lowercase English letters and digits.
- Letters are at even indices and digits at odd indices.
- Every replacement is at most `'z'`.
