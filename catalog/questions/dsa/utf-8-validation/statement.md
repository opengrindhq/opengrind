You get a list `data` of integers, each one byte: a value from 0 to 255, read as eight bits. Decide whether the whole list splits, in order, into valid UTF-8 characters.

A character takes one to four bytes. The leading bits of its first byte say how many:

- `0`: one byte
- `110`: two bytes
- `1110`: three bytes
- `11110`: four bytes

No other start is allowed. Every byte of a character after the first must start with `10`.

Return `true` if the list splits into complete characters with no byte left over, and `false` otherwise. Check only these patterns, not which character the bytes stand for.

The picture below shows the bytes of the fourth example in binary.

<figure data-figure="question"></figure>

## Constraints

- `1 <= data.length <= 2 * 10^4`
- `0 <= data[i] <= 255`
