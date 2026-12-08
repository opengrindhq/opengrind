Given an unsigned 64-bit integer `x`, return the integer made by reversing its eight bytes. The lowest byte of `x` becomes the highest byte of the answer, the next byte becomes the second highest, and so on, so the highest byte of `x` becomes the lowest. This converts a value between little-endian and big-endian layouts.

Both `x` and the answer are passed as decimal strings, the base-10 digits of the integer with no leading zeros. The string form is only for input and output. Aim to do the byte work with bitwise operators rather than strings or arrays of digits or bytes; the tests check only the returned value.

## Constraints

- `x` is the decimal digits of an integer with `0 <= x <= 2^64 - 1`
