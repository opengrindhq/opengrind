You are given a binary string `s`, made only of the characters `'0'` and `'1'`. You may repeat the following move any number of times.

Pick a position `i` where `s[i]` is `'1'` and `s[i + 1]` is `'0'`. The one at position `i` slides to the right across the zeros that follow it. It stops just before the next `'1'`, or at the last position if no '1' comes after it.

Return the largest number of moves you can make.

## Constraints

- `1 <= s.length <= 10^5`
- `s` contains only the characters `'0'` and `'1'`.
