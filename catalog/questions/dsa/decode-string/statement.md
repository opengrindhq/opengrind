Some text is written in a shorthand. A part written as `k[text]` means the text inside the square brackets is repeated `k` times in a row. The count `k` is always a positive whole number, and brackets can sit inside other brackets. Letters outside any brackets appear once, in order.

Decode the whole string and return the plain text it stands for. The input is always well formed: every opening bracket has a closing one, and digits appear only as counts.

## Constraints

- `1 <= s.length <= 30`
- `s` holds lowercase letters, digits and square brackets only
- `s` is always a valid encoding
- every pair of brackets holds at least one character
- every count is between `1` and `300`
- the decoded text has at most `10^5` characters
