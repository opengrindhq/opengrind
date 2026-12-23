Workers stand in a line, at positions counted from 0. Worker `i` asks for `costs[i]` to be hired. You hire exactly `k` workers, one in each session.

In each session:

- Look at the first `candidates` and the last `candidates` of the workers still in the line. If fewer than `2 * candidates` are left, that is all of them.
- Hire the cheapest worker among those. If several ask the same lowest amount, hire the one who stands earliest in the line.
- The hired worker leaves the line.

<figure data-figure="question"></figure>

Return the total amount paid to the `k` workers.

## Constraints

- `1 <= costs.length <= 10^5`
- `1 <= costs[i] <= 10^5`
- `1 <= k, candidates <= costs.length`
