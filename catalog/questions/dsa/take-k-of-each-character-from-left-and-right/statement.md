A string `s` is made only of the letters `a`, `b` and `c`, and you are given a non-negative integer `k`.

In one minute you may take the leftmost character still in the string, or the rightmost one. A taken character joins your collection and leaves the string.

Return the smallest number of minutes needed to own at least `k` copies of each of `a`, `b` and `c`. If no sequence of moves collects that many, return `-1`.

## Constraints

- `1 <= s.length <= 10^5`
- `s` contains only the letters `a`, `b` and `c`
- `0 <= k <= s.length`
