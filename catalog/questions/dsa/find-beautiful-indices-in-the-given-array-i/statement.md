The input is a text `s`, two patterns `a` and `b`, and a distance limit `k`. Positions in `s` are counted from 0.

A position `i` is beautiful when both of these hold:

- `a` appears in `s` starting at `i`, so the letters of `s` from `i` onward match all of `a`.
- There is a position `j` where `b` appears in `s` starting at `j`, and the distance between `i` and `j` is at most `k`. The distance is the absolute difference of the two positions.

Return every beautiful position, sorted from smallest to largest. If there are none, return an empty list.

## Constraints
- 1 <= `k` <= `s.length` <= 10^5
- 1 <= `a.length` <= 10
- 1 <= `b.length` <= 10
- `s`, `a` and `b` contain only lowercase English letters.
