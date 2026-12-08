There are `n` cities, numbered from 0 to `n - 1`. Roads join pairs of cities. Road `[u, v, w]` joins cities `u` and `v`, and travelling it in either direction costs `w`. Roads may repeat, and some cities may have no road at all.

Every city sells apples. The apple in city `i` costs `apple_cost[i]`. You are also given a multiplier `k`.

Pick a starting city `i`. You travel from `i` to some city `j`, which may be `i` itself, buy one apple there, and travel back to `i` along the same roads. The trip out costs the normal road prices. Every road on the trip back costs `k` times its normal price. The total cost is the trip out, plus the apple price, plus the trip back.

Return a list of `n` numbers, where entry `i` is the least total cost when starting from city `i`. Every city can buy its own apple, so every entry has an answer.

## Constraints

- `1 <= n <= 10^5`
- `0 <= roads.length <= 10^5`
- `0 <= u, v < n` and `1 <= w <= 1000` for each road `[u, v, w]`
- `0 <= apple_cost[i] <= 10^6`
- `1 <= k <= 10^4`
