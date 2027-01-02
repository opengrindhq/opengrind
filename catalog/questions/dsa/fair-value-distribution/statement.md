Each player has a final score, listed in `points`. The list `values` is a pool of reward items. Each entry is one item, so the same value can appear several times.

Give each player one item so that these rules hold:

- Players with the same score get the same value.
- A player with a higher score gets a strictly greater value than a player with a lower score.
- Each value is given out no more times than it appears in the pool. Items may be left over.
- Each score gets the smallest value the rules allow.

Return the value each player gets, in the same order as `points`. If no assignment follows the rules, return an empty list.

The picture shows the fourth example. Every cell in the pool is one item.

<figure data-figure="question"></figure>

## Constraints

- `1 <= points.length <= 10^5`
- `0 <= points[i] <= 10^9`
- `1 <= values.length <= 10^5`
- `0 <= values[i] <= 10^9`
