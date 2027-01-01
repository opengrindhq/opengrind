You hold five cards. Card `i` has the rank `ranks[i]` and the suit `suits[i]`.

<figure data-figure="question"></figure>

Name the best hand the five cards make, using one of these strings, from best to worst:

- `"Flush"`: all five cards share one suit.
- `"Three of a Kind"`: at least three cards share one rank.
- `"Pair"`: at least two cards share one rank.
- `"High Card"`: none of the above.

The strings are case-sensitive, so copy them exactly.

## Constraints

- `ranks.length == 5` and `suits.length == 5`
- `1 <= ranks[i] <= 13`, and every rank is an integer
- Each suit is one of `'a'`, `'b'`, `'c'` or `'d'`.
- No two cards share both the same rank and the same suit.
