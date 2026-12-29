You are given `grid`, `n` rows of balls. Rows can have different lengths. Each ball has one of 26 colors, written as a capital letter from A to Z.

<figure data-figure="question"></figure>

You may recolor any ball to any of the 26 colors. When you are done, every row must follow both rules:

- the row uses at most two different colors
- no two balls next to each other in the row have the same color

Different rows may use different colors. Balls above and below each other don't matter.

Return the smallest number of balls you must recolor. It is 0 when every row already follows the rules.

## Constraints

- `1 <= n <= 2000`
- `1 <= balls in a row <= 50`
- Each ball is one capital letter from A to Z.
