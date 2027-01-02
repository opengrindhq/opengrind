A delivery company is opening a service centre in a new city. Each customer is a point on a map. Choose where to put the centre so that the sum of the straight-line distances from it to all the customers is as small as possible.

The centre can be anywhere on the map. Its coordinates can be fractions, and it may be at the same place as a customer.

<figure data-figure="question"></figure>

You are given `positions`, where `positions[i]` is `[x, y]`, the place of customer `i`. Several customers may share a place. Return the smallest possible sum. An answer within 0.00001 of the true value is accepted.

## Constraints

- `1 <= positions.length <= 50`
- `positions[i].length == 2`
- `0 <= x, y <= 100` for every customer, and both are integers
