You are given a text `s` and a pattern `p`. Decide whether the pattern matches the whole text.

The pattern is made of these pieces:

- A lowercase letter matches that same letter.
- A `.` matches any one letter.
- A `*` belongs to the letter or `.` just before it. Together they match zero or more letters in a row, each of which that letter or `.` matches. So `.*` can match any run of letters, even different ones.

The picture below shows the text and the pattern of the first example.

<figure data-figure="question"></figure>

Return `true` if the pattern matches the text from its first letter to its last, and `false` if any letter is left over.

## Constraints

- `1 <= s.length <= 20`
- `1 <= p.length <= 20`
- `s` contains only lowercase letters.
- `p` contains only lowercase letters, `.` and `*`.
- Every `*` comes right after a letter or a `.`.
