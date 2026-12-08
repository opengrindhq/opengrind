Workers stand in a line. Worker `i` asks for `costs[i]` to be hired. You must hire exactly `k` workers, one in each of `k` sessions.

In each session, look at the workers who are still available. Take the first `candidates` of them and the last `candidates` of them. Hire the cheapest worker from those, and if two of them ask the same amount, hire the one who stands earlier in the line. If fewer than `2 * candidates` workers are still available, the two groups overlap, so you choose among all of the remaining workers.

Return the total amount paid to the `k` workers you hire.

## Constraints

- `1 <= costs.length <= 10^5`
- `1 <= costs[i] <= 10^5`
- `1 <= k, candidates <= costs.length`
