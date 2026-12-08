You are given `n` rectangles. Rectangle `i` has width `rectangles[i][0]` and height `rectangles[i][1]`.

Two rectangles `i` and `j`, with `i < j`, are interchangeable when their width divided by their height is the same for both. The two ratios must be exactly equal.

Count the pairs of rectangles that are interchangeable. Each pair counts once, and a rectangle may take part in many pairs.

## Constraints

- `n == rectangles.length`
- `1 <= n <= 10^5`
- `rectangles[i].length == 2`
- `1 <= rectangles[i][0], rectangles[i][1] <= 10^5`
