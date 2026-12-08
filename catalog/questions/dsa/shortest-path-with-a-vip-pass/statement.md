There are `n` cities numbered from `0` to `n - 1`, where `n` is the length of `cost`. Each road joins two cities, and you can drive it either way.

`cost[i]` is the charge for leaving city `i`. Each road has a toll. A trip from `src` to `dst` is a walk along roads. Every step pays the toll of its road, and every city you leave pays its charge. The city `dst` is never left, so it costs nothing.

You may use one VIP pass on one step, from city `u` to city `v`, or use none. Using it on that step makes leaving `u` free, and makes leaving `v` cost double its charge. The toll of that step is still paid.

Return the least total cost of a trip from `src` to `dst`, or `-1` if no trip exists. If `src` equals `dst`, the answer is `0`.

The roads come as one flat list `roads`, read in groups of three: `[a, b, toll]` joins cities `a` and `b` with that toll. So the first road is at positions 0, 1 and 2, the second at 3, 4 and 5, and so on.

## Constraints

- `2 <= n <= 20000`, where `n` is the length of `cost`
- `0 <= cost[i] <= 10^4`
- `len(roads)` is a multiple of 3 and at most `120000`
- Every city number in `roads` is at least 0 and below `n`, and every toll is between 0 and `10^4`
- `0 <= src < n` and `0 <= dst < n`
