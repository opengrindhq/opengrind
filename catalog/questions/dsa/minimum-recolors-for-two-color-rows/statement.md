You are given a grid of balls with `n` rows and `m` columns. Each ball has one of 26 colors, written as a capital letter from A to Z.

You may recolor any ball to any of the 26 colors. Each recolored ball counts as one replacement. Afterward, every row must satisfy both rules:

- the row uses at most two distinct colors
- no two neighboring balls in the same row share a color

Return the minimum number of replacements needed.

## Constraints

- `1 <= n <= 2000`
- `1 <= m <= 50`
- Each ball is one capital letter from A to Z.
