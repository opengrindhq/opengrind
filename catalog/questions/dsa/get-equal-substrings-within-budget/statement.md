You are given two strings of the same length, `s` and `t`, and a budget, `max_cost`.

Changing the letter at one position of `s` into the letter at the same position of `t` costs the distance between the two letters in the alphabet. Changing `a` to `d` costs 3, and so does `d` to `a`. A letter that stays the same costs 0.

Pick a substring of `s`, a run of neighbouring positions, and change every letter in it. The cost is the sum of its letters' costs, and it must be at most `max_cost`.

Return the length of the longest substring you can change this way. If no single letter fits the budget, return 0.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 10^5`
- `t.length == s.length`
- `0 <= max_cost <= 10^6`
- `s` and `t` contain only lowercase English letters.
