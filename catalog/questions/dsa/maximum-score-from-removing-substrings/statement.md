You get a string `s` of lowercase letters, and two point values, `x` and `y`.

One move removes two letters that stand side by side:

- Removing `ab`, an `a` and then a `b`, scores `x` points.
- Removing `ba`, a `b` and then an `a`, scores `y` points.

After a move, the two ends of the gap join, so letters that were apart can now stand side by side. Make as many moves as you like, in any order.

Return the most points you can score. If no move is possible, return `0`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 10^5`
- `1 <= x, y <= 10^4`
- `s` holds only lowercase English letters.
