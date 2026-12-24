Given a string `query_i_p`, decide whether it is a valid IPv4 address, a valid IPv6 address, or neither.

An **IPv4** address is four parts with one dot between each two. Each part is a number from 0 to 255, written in decimal digits. It has no extra zero in front, so `7` and `0` are fine but `07` and `00` are not.

An **IPv6** address is eight groups with one colon between each two. Each group is one to four hexadecimal digits: `0` to `9`, and `a` to `f` in either case. Zeros in front are allowed here. Every group must be written out, so short forms such as `::1` are not valid.

<figure data-figure="question"></figure>

Return `"IPv4"`, `"IPv6"` or `"Neither"`.

## Constraints

- `query_i_p` consists only of English letters, digits, and the characters `.` and `:`.
