Some cards lie in a row. Card `i` is worth `card_points[i]` points.

Take exactly `k` cards, one at a time. Each one must be at the left end or the right end of the cards still in the row.

<figure data-figure="question"></figure>

Your score is the total of the points on the cards you took. Return the largest score you can get.

Different cards can be worth the same number of points.

## Constraints

- `1 <= card_points.length <= 10^5`
- `1 <= card_points[i] <= 10^4`
- `1 <= k <= card_points.length`
