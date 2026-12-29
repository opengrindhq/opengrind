You get a list of integers `nums` and a list of updates, `queries`. Each query is a pair `[pos, x]`. Process the queries in order. For each one:

1. Set `nums[pos]` to `x`. The change stays for all later queries.
2. Find the largest sum you can get by picking values of `nums` so that no two picked values are next to each other in the list. You may pick nothing, which gives 0.

Add up the largest sums of all the queries. Return that total modulo `10^9 + 7`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 5 * 10^4`
- `-10^5 <= nums[i] <= 10^5`
- `1 <= queries.length <= 5 * 10^4`
- `queries[i] = [pos, x]`, with `0 <= pos <= nums.length - 1` and `-10^5 <= x <= 10^5`
