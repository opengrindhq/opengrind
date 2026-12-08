You are given a string `s` made only of the digits `1` to `9`, and an integer `k`.

Cut `s` into consecutive pieces so that every digit belongs to exactly one piece. A piece is allowed when the whole number it spells is at most `k`. A piece reads as an ordinary base-10 number, so `"16"` is sixteen and `"1"` is one.

Return the fewest pieces in any valid cut. If no cut works, return `-1`.

## Constraints

- `1 <= s.length <= 10^5`
- `s` contains only the digits `1` to `9`
- `1 <= k <= 10^9`
