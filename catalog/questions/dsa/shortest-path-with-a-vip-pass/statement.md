There are `n` cities, numbered `0` to `n - 1`, joined by roads you can drive either way. A trip goes from `src` to `dst` along roads, and may visit a city more than once.

- Each road has a toll. Every step pays the toll of its road.
- `cost[i]` is the charge for leaving city `i`. You pay it each time you leave that city. A trip ends in `dst`, so you never pay to leave there.

You may use one VIP pass on one step of the trip. For a step from city `u` to city `v`:

- leaving `u` is free;
- leaving `v` on the next step costs double its charge. If the trip ends at `v`, nothing is doubled.

The toll of the step is still paid.

Return the least total cost of a trip from `src` to `dst`, or `-1` if no trip exists. If `src` equals `dst`, the answer is `0`.

<figure data-figure="question"></figure>

The roads come as one flat list `roads`, read in groups of three: `a, b, toll` joins cities `a` and `b` with that toll. Two cities may have more than one road between them.

## Constraints

- `2 <= n <= 20000`, where `n` is the length of `cost`
- `0 <= cost[i] <= 10^4`
- `len(roads)` is a multiple of 3 and at most `120000`; it may be 0
- No road joins a city to itself
- Every city number in `roads` is at least 0 and below `n`, and every toll is between 0 and `10^4`
- `0 <= src < n` and `0 <= dst < n`
