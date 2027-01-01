`hours[i]` is how long task `i` took, in hours.

Count the pairs of tasks whose times add up to a whole number of days. In other words, count the pairs of positions `i < j` where `hours[i] + hours[j]` is a multiple of 24, such as 24, 48 or 72.

<figure data-figure="question"></figure>

Pairs are counted by position, so two tasks that took equally long are still two tasks. Return the number of pairs, or 0 if there are none.

## Constraints

- `1 <= hours.length <= 5 * 10^5`
- `1 <= hours[i] <= 10^9`
