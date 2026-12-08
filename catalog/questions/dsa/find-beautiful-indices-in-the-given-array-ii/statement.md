You are given a text `s` and two patterns `a` and `b`, plus a distance `k`.

A position `i` in `s` is lucky when both of these hold:

- `a` appears in `s` starting at position `i`.
- `b` appears in `s` starting at some position `j` that is at most `k` away from `i`. In other words, `|j - i|` is at most `k`, whichever side `j` is on.

Return every lucky position in increasing order. If no position is lucky, return an empty list.

Positions start at 0. Matches may overlap each other, and `b` may start at the same position as `a`.

## Constraints

- `1 <= k <= s.length <= 5 * 10^5`
- `1 <= a.length <= 5 * 10^5`
- `1 <= b.length <= 5 * 10^5`
- `s`, `a` and `b` contain only lowercase English letters.
