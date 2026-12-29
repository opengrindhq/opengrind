You are given a string `s` of digits from `1` to `9`, and an integer `k`.

Cut `s` into pieces of neighbouring digits, so that every digit is in exactly one piece. Read each piece as an ordinary number: the piece `16` is sixteen. No piece may be more than `k`. A piece equal to `k` is allowed.

<figure data-figure="question"></figure>

Return the fewest pieces you can cut `s` into. Leaving `s` whole counts as one piece. If no cut works, return `-1`.

## Constraints

- `1 <= s.length <= 10^5`
- `s` contains only the digits `1` to `9`.
- `1 <= k <= 10^9`
