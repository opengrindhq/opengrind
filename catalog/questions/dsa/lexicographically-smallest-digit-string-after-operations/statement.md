You get a string `s` of digits from `0` to `9`, with an even length. You also get two numbers, `a` and `b`. You may use these two moves as often as you like, in any order:

- Add: add `a` to every digit at an odd index, counting indices from 0. A digit wraps around after 9, so 9 plus 1 becomes 0.
- Rotate: rotate the string right by `b` positions, so the last `b` digits move to the front. For example, `4807` rotated right by 1 becomes `7480`.

Return the smallest string you can reach. Two strings of the same length are compared digit by digit from the left, and the one with the smaller digit at the first place where they differ is smaller.

## Constraints

- `2 <= s.length <= 100`
- `s.length` is even.
- `s` contains only the digits `0` to `9`.
- `1 <= a <= 9`
- `1 <= b <= s.length - 1`
