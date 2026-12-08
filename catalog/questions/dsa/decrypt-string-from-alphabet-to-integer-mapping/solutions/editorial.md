## Read left to right, one letter at a time

The string is a run of letters, and each letter is either one digit (`1` to `9`) or two digits followed by a hash (`10#` to `26#`). The hash is the key. It always sits exactly two places after the first digit of a code, so the character two places ahead tells you what the current digit is.

Walk the string from the front with an index. If the character two places ahead is a `#`, the two digits here form one letter: take them, add the letter, and move three places. Otherwise, the digit here is a letter on its own: take it and move one place. The bounds check on the lookahead stops the walk from reading past the end.

On `25#4`, the walk goes like this:

| Index | Character | Character two ahead | Read | Letter | Next index |
|---|---|---|---|---|---|
| 0 | `2` | `#` | `25#` | `y` | 3 |
| 3 | `4` | none | `4` | `d` | 4 |

The result is `yd`.

Each character is read once, so the time is O(n). The only extra memory is the output, so the space is O(n) for the answer, and the scan itself uses constant space. With the length capped at 1000, even a slower idea would be fast enough, but this one needs no more work than a single pass.
