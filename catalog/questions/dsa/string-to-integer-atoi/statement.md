Write `my_atoi(s)`. It reads the integer at the start of the string `s` and returns it as a signed 32-bit integer.

Read from left to right:

1. Skip any spaces at the start.
2. If the next character is `+` or `-`, it is the sign. Take one sign at most. With no sign, the number is positive.
3. Read digits until a character that is not a digit, or the end of the string. Leading zeros are allowed.
4. Ignore everything after that.

If step 3 reads no digit, return 0. That includes an empty string, a sign with a space after it, and two signs in a row.

<figure data-figure="question"></figure>

The number may not fit in 32 bits. Below -2^31, return -2^31. Above 2^31 - 1, return 2^31 - 1.

## Constraints

- `0 <= s.length <= 200`
- `s` contains only letters, digits, spaces, `+`, `-` and `.`
