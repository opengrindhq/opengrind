You are given a string `s` of lowercase letters and a number of steps `t`. Each step changes every letter at the same time:

- A letter other than `z` becomes the next letter of the alphabet. So `a` becomes `b`, and `y` becomes `z`.
- A `z` becomes two letters, `a` followed by `b`.

<figure data-figure="question"></figure>

Return the number of letters in the string after exactly `t` steps. The number can be very large, so return it modulo `10^9 + 7`.

## Constraints
- `1 <= s.length <= 10^5`
- `s` contains only lowercase English letters.
- `1 <= t <= 10^5`
