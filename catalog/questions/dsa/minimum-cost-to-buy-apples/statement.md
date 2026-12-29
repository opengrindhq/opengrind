There are `n` cities, numbered from 0 to `n - 1`. Roads join pairs of cities. Road `[u, v, w]` joins cities `u` and `v`, and travelling it in either direction costs `w`. Two cities may have several roads between them, a road may lead back to its own city, and some cities may have no road at all.

Every city sells apples. One apple in city `i` costs `apple_cost[i]`. You are also given a multiplier `k`.

For each city `i`, find the cheapest way to start there, buy one apple and come back:

- Travel from `i` to some city `j`. The trip out costs the normal road prices.
- Buy one apple in city `j`, for `apple_cost[j]`.
- Travel back to `i` by the same roads. On the way back, every road costs `k` times its normal price.

City `j` may be `i` itself, with no travel at all. So every city has an answer.

<figure data-figure="question"></figure>

Return a list of `n` numbers, where entry `i` is the least total cost when starting from city `i`.

## Constraints

- `1 <= n <= 10^5`
- `0 <= roads.length <= 10^5`
- `0 <= u, v < n` and `1 <= w <= 1000` for each road `[u, v, w]`
- `apple_cost.length == n`
- `0 <= apple_cost[i] <= 10^6`
- `1 <= k <= 10^4`
