You have candy of `n` types, numbered from 0 to `n - 1`. Type `i` has `candies_count[i]` pieces.

You eat in a fixed order: every candy of type 0 first, then every candy of type 1, and so on. Eating starts on day 0. Each day you must eat at least one candy and at most the daily cap, and you keep going until every candy is gone. Days after that do not count.

Each query is `[favorite_type, favorite_day, daily_cap]`. Queries are independent: a query asks whether, with its own daily cap, you can eat a candy of `favorite_type` on day `favorite_day`. Within one day you may eat candies of more than one type, as long as the order above is kept.

Return one boolean per query: `true` when it is possible, and `false` when it is not.

## Constraints

- `1 <= candies_count.length <= 10^5`
- `1 <= candies_count[i] <= 10^5`
- `1 <= queries.length <= 10^5`
- `queries[i].length == 3`
- `0 <= favorite_type < candies_count.length`
- `0 <= favorite_day <= 10^9`
- `1 <= daily_cap <= 10^9`
