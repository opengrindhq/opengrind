Some kids each hold some candies. `candies[i]` is the number of candies kid `i` holds. You also have `extra_candies` spare candies.

For each kid, imagine that this kid alone gets all the spare candies. Mark the kid `true` if nobody in the group would then hold more than they do. Otherwise mark the kid `false`. A tie for the most counts as `true`, so several kids can be marked `true`.

<figure data-figure="question"></figure>

Return the list of marks, one for each kid, in the same order as `candies`.

## Constraints

- `2 <= candies.length <= 100`
- `1 <= candies[i] <= 100`
- `1 <= extra_candies <= 50`
