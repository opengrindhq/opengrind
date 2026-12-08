A color code is a `#` sign followed by six hex digits, written with `0` to `9` and capital `A` to `F`. Read the digits as three pairs: the first pair is red, the next is green, and the last is blue. Each pair is a number from 0 to 255.

A tidy color is one where every pair is a single digit written twice, such as `00`, `11`, up to `FF`. That gives 16 choices for each pair.

For a given color, find the tidy color with the smallest distance to it. The distance is the sum, over the three pairs, of the squared gap between the two numbers. Output the chosen tidy color in the same format as the input: a `#` sign and six capital hex digits.

## Constraints

- `color` is exactly 7 characters long.
- `color[0]` is `#`, and the other six characters are digits `0` to `9` or uppercase letters `A` to `F`.