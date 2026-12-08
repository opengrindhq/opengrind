You get a binary string `s`, made only of `0` and `1`, and a number `num_ops`.

You may flip at most `num_ops` characters. Flipping a character turns a `0` into a `1`, or a `1` into a `0`. Flipping the same position twice never helps, so you only choose which positions to flip.

After the flips, look at the runs in the string. A run is a block of equal characters that sit next to each other, and it can be one character long. Return the smallest length the longest run can have after at most `num_ops` flips.

## Constraints

- `1 <= s.length <= 10^5`
- `s` contains only `0` and `1`
- `0 <= num_ops <= s.length`
