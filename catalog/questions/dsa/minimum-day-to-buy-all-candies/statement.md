There are `N` kinds of candy, numbered from 0. You need `counts[i]` candies of kind `i`, and every one of them must be bought.

Coins arrive once a day. At the start of day 1 you have 1 coin, and each later day brings 1 more. Coins you keep carry over, and coins that arrive on a day can be spent that day.

A candy costs 2 coins at the normal price. The shop also has `M` sale offers. Offer `j` says that kind `offer_types[j]` is on sale on day `offer_days[j]`. On that day, each candy of that kind costs 1 coin. You may buy any number of candies on any day, as long as you can pay for them then.

<figure data-figure="question"></figure>

Return the earliest day by which every candy can be bought.

Offers come in any order and may repeat a day, a kind or both. There may be no offers at all.

## Constraints

- `1 <= N <= 100000`
- `1 <= counts[i] <= 100`
- `0 <= M <= 100000`, and `offer_days` and `offer_types` each have `M` values
- `1 <= offer_days[j] <= 10^9`
- `0 <= offer_types[j] < N`
- The answer fits in a 32-bit integer.
