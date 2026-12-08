Start with a lowercase string `s` and a number of steps `t`. Each step changes every letter at the same time. A letter other than `z` moves to the next letter of the alphabet, so `a` becomes `b` and `y` becomes `z`. A `z` splits into two letters: `a` followed by `b`.

Return the number of letters in the string after exactly `t` steps. That count can grow very large, so give it modulo `10^9 + 7`.

## Constraints
- `1 <= s.length <= 10^5`
- `s` contains only lowercase English letters.
- `1 <= t <= 10^5`
