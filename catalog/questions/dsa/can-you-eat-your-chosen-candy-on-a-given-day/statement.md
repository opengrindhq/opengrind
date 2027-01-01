You have candies of `n` types, numbered `0` to `n - 1`. There are `candies_count[i]` candies of type `i`.

You eat them in a fixed order: every candy of type 0, then every candy of type 1, and so on. Eating starts on day 0. Each day you eat at least one candy and at most the daily cap, until every candy is gone. One day may cover candies of several types.

Each query is `[favorite_type, favorite_day, daily_cap]`. It asks whether some way of eating, with that daily cap, has you eat at least one candy of type `favorite_type` on day `favorite_day`. Every query starts again with all the candies.

<figure data-figure="question"></figure>

Return a list with one boolean for each query, in order: `true` if it is possible, `false` if not.

## Constraints

- `1 <= candies_count.length <= 10^5`
- `1 <= candies_count[i] <= 10^5`
- `1 <= queries.length <= 10^5`
- `queries[i].length == 3`
- `0 <= favorite_type < candies_count.length`
- `0 <= favorite_day <= 10^9`
- `1 <= daily_cap <= 10^9`
