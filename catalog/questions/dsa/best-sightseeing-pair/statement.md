A route passes a row of sightseeing spots, numbered from 0. You are given the list `values`, where `values[i]` is the rating of spot `i`.

Choose two spots, `i` and `j`, with `i < j`. The pair scores the sum of its two ratings, minus the number of steps between the spots, which is `j - i`.

<figure data-figure="question"></figure>

Return the highest score any pair can reach.

## Constraints

- The route has between 2 and 5 * 10^4 spots.
- Each rating is an integer from 1 to 1000. Ratings can repeat.
