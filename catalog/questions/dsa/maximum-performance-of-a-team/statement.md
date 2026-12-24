There are `n` workers, numbered from `0` to `n - 1`. Worker `i` has speed `speed[i]` and efficiency `efficiency[i]`. Values may repeat.

Choose a team of at least one and at most `k` different workers. A team's performance is the sum of its members' speeds, multiplied by the lowest efficiency among them.

<figure data-figure="question"></figure>

Find the largest performance any team can reach, and return it modulo `10^9 + 7`. Take the modulo only of that largest value: teams are compared by their full performance.

## Constraints

- `1 <= k <= n <= 10^5`
- `speed.length == efficiency.length == n`
- `1 <= speed[i] <= 10^5`
- `1 <= efficiency[i] <= 10^8`
