You get a string `s` of digits with an even length, and two numbers, `a` and `b`. You may make these two moves as often as you like, in any order:

- **Add:** add `a` to every digit at an odd index, counting indices from 0. A digit wraps around after 9, so 9 plus 1 becomes 0.
- **Rotate:** move the last `b` digits of the string to the front, keeping their order. For example, `4807` rotated by 1 becomes `7480`.

Return the smallest string you can reach. You may also make no move at all.

The strings all have the same length. To compare two of them, find the first place where they differ: the one with the smaller digit there is smaller. Keep any leading zeros.

<figure data-figure="question"></figure>

## Constraints

- `2 <= s.length <= 100`
- `s.length` is even.
- `s` contains only the digits `0` to `9`.
- `1 <= a <= 9`
- `1 <= b <= s.length - 1`
