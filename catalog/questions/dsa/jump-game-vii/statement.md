You are given a binary string `s`, where each character is `'0'` or `'1'`, and two whole numbers, `min_jump` and `max_jump`.

You start at position 0, which holds `'0'`. From position `i` you may jump to position `j` when both of these hold:

- `i + min_jump <= j <= i + max_jump`, and
- `j` is a position inside the string, and `s[j]` is `'0'`.

Return `true` if you can land on the last position, and `false` otherwise.

## Constraints

- `2 <= s.length <= 10^5`
- `s[i]` is either `'0'` or `'1'`
- `s[0] == '0'`
- `1 <= min_jump <= max_jump < s.length`
