A color code is a `#` followed by six hex digits. Hex is counting in base 16: the digits are `0` to `9`, then `A` to `F` for 10 to 15. Read the six digits as three pairs, for red, green and blue. Each pair is a number from 0 (`00`) to 255 (`FF`).

A tidy color is one where every pair is a single digit written twice: `00`, `11`, and so on up to `FF`.

The distance between two colors is found one pair at a time. Take the difference between the two reds, the two greens and the two blues. Square each difference and add the three squares.

Given `color`, return the tidy color with the smallest distance to it. There is always exactly one. Write it in the same format, with capital letters.

<figure data-figure="question"></figure>

## Constraints

- `color` is exactly 7 characters long.
- `color[0]` is `#`, and the other six characters are digits `0` to `9` or uppercase letters `A` to `F`.
