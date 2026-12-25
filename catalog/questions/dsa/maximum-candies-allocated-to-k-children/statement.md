You have several piles of candy. Pile `i` holds `candies[i]` candies. You may split a pile into smaller piles, as many times as you like, but you may never merge two piles.

Give each of `k` children the same number of candies. A child's candies must all come from one pile. One pile can feed several children, and any candy left over is not used.

<figure data-figure="question"></figure>

Return the largest number of candies each child can get. If not every child can get at least one candy, return `0`.

## Constraints

- `1 <= candies.length <= 10^5`
- `1 <= candies[i] <= 10^7`
- `1 <= k <= 10^12`
