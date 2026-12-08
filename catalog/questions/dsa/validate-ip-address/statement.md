Given a string `query_i_p`, decide which kind of internet address it spells.

An IPv4 address has four parts separated by dots. Each part is a decimal number from 0 to 255. A part must not start with a zero unless it is exactly `0`, so `7` and `0` are fine but `07` is not.

An IPv6 address has eight groups separated by colons. Each group has between one and four hexadecimal digits. The digits are `0` to `9`, and `a` to `f` in either case. Leading zeros inside a group are allowed. Empty groups and shortened forms are not allowed.

Return `"IPv4"` if the string is a valid IPv4 address, `"IPv6"` if it is a valid IPv6 address, and `"Neither"` if it is neither.

## Constraints

- `query_i_p` consists only of English letters, digits, and the characters `.` and `:`.
