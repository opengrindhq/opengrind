## Shift each capital by its code gap

Every character has a number in the character table. In that table the capital letters run from `A` (65) to `Z` (90), and each small letter sits exactly 32 above its capital: `a` is 97, and `z` is 122.

So the job is one pass over the string. For each character, check whether its number is between 65 and 90. If it is, add 32 and turn the number back into a character. If it is not, copy the character unchanged. Digits, spaces and punctuation never fall in that range, so they are never touched.

Take `s = "Mixed CASE 42!"`:

| Character | Number | In 65 to 90? | Output |
|---|---|---|---|
| M | 77 | yes, becomes 109 | m |
| i | 105 | no | i |
| C | 67 | yes, becomes 99 | c |
| 4 | 52 | no | 4 |
| ! | 33 | no | ! |

The rest of the string is handled the same way, and the output is `mixed case 42!`.

The string is read once, so the time is O(n). The output needs about n characters, so the space is O(n) for the result.
