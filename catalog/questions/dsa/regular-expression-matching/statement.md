You are given a text `s` and a pattern `p`. Decide whether the pattern matches the whole text.

The pattern is made of these pieces:

- A lowercase letter matches that same letter in the text.
- A `.` matches any one letter.
- A letter or a `.` followed by `*` matches zero or more letters in a row, where each of those letters is matched by the letter or `.` in front of the star.

Every `*` in the pattern comes right after a letter or a `.`. The whole text has to be used up. A match that stops early does not count.

Return `true` if the pattern matches the whole text, otherwise `false`.

## Constraints

- `1 <= s.length <= 20`
- `1 <= p.length <= 20`
- `s` contains only lowercase letters.
- `p` contains only lowercase letters, `.` and `*`.
- Every `*` follows a letter or a `.`.
