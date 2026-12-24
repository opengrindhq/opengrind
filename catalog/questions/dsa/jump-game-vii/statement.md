You are given a string `s` of `'0'` and `'1'` characters, and two integers, `min_jump` and `max_jump`.

<figure data-figure="question"></figure>

You start at position 0, which always holds `'0'`. Each jump goes forward by at least `min_jump` and at most `max_jump` places. It must land inside the string, on a position that holds `'0'`.

Return `true` if you can reach the last position, and `false` otherwise.

## Constraints

- `2 <= s.length <= 10^5`
- `s[i]` is either `'0'` or `'1'`
- `s[0] == '0'`
- `1 <= min_jump <= max_jump < s.length`
