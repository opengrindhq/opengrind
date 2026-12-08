A route passes a row of sightseeing spots. Each spot has a rating, and the spots are numbered from 0.

Choose two spots, the earlier one at position `a` and the later one at position `b`, with `a < b`. The score of the pair is the sum of their two ratings, minus the number of steps between them, which is `b - a`.

Return the highest score that any pair can reach.

## Constraints

- The route has between 2 and 5 * 10^4 spots.
- Each rating is an integer from 1 to 1000.
