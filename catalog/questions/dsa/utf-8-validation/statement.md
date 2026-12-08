You get a list `data` of integers. Each integer is one byte, so its value is from 0 to 255. Decide whether the bytes split into characters that follow the UTF-8 encoding.

A character takes one to four bytes. The first byte of a character tells you how long it is:

- A byte whose top bit is 0 is a complete one-byte character.
- A byte that starts with `110` begins a two-byte character.
- A byte that starts with `1110` begins a three-byte character.
- A byte that starts with `11110` begins a four-byte character.

Every later byte of a multi-byte character must start with `10`. Any other pattern is not a valid character. A character cut off at the end of the list is also invalid.

Return `true` if the whole list splits into valid characters, and `false` otherwise.

## Constraints

- `1 <= data.length <= 2 * 10^4`
- `0 <= data[i] <= 255`
