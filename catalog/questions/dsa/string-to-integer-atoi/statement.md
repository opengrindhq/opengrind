Write `my_atoi(s)`. It reads an integer from the start of a string and returns it as a signed 32-bit integer. It is a lenient parser: it reads what it can and ignores whatever comes after.

Read the string from left to right:

1. Skip any spaces at the start. Only the space character counts here.
2. If the next character is `+` or `-`, take it as the sign. With no sign, the number is positive.
3. Read digits one at a time, leading zeros included. Stop at the first character that is not a digit, or at the end of the string.
4. If the sign is followed by something other than a digit, or no digit is read at all, the answer is 0.

The number may not fit in 32 bits. If it is below -2^31, the answer is -2^31. If it is above 2^31 - 1, the answer is 2^31 - 1. Otherwise the answer is the number itself.

## Constraints

- `0 <= s.length <= 200`
- `s` contains only letters, digits, spaces, `+`, `-` and `.`
