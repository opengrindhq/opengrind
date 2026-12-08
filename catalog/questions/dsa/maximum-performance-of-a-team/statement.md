There are `n` candidate workers available, indexed from `0` to `n - 1`. Worker `i` has a speed given by `speed[i]` and an efficiency given by `efficiency[i]`.

Select a team of at least one and at most `k` distinct workers to maximize the team's total performance.

The performance of a selected team is defined as the sum of the speeds of the team members multiplied by the lowest efficiency among those members.

Find the largest performance any valid team can reach, comparing the true (unreduced) performance values. Because that largest value can be huge, return it modulo `10^9 + 7`.

## Constraints

- `1 <= k <= n <= 10^5`
- `speed.length == n`
- `efficiency.length == n`
- `1 <= speed[i] <= 10^5`
- `1 <= efficiency[i] <= 10^8`
