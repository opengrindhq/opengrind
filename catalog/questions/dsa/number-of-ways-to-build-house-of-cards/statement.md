A house of cards is built from rows of triangles. A triangle is two leaning cards. Between two neighbouring triangles in the same row lies one flat card. So a row of `t` triangles uses `2t` leaning cards and `t - 1` flat cards: `3t - 1` cards in all.

Rows stack upward. Each row must have fewer triangles than the row below it, so the bottom row is the widest. A house has one or more rows.

Given `n`, return how many different houses use exactly `n` cards, with no card left over. Two houses are different when their rows differ in number of triangles.

## Constraints

- `1 <= n <= 500`
