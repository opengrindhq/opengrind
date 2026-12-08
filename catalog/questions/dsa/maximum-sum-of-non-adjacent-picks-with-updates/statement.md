You get an array `nums` of integers and a list of `queries`. Each query is a pair `[pos, x]`. Process the queries in order. For each query, set `nums[pos]` to `x`, and then find the largest total you can get by picking some elements of `nums` so that no two picked elements sit next to each other in the array. Picking nothing is allowed, so the best total is never below 0.

Return the sum of the best totals for all the queries, taken modulo `10^9 + 7`.

## Constraints

- `1 <= nums.length <= 5 * 10^4`
- `-10^5 <= nums[i] <= 10^5`
- `1 <= queries.length <= 5 * 10^4`
- `queries[i] = [pos, x]`, with `0 <= pos <= nums.length - 1` and `-10^5 <= x <= 10^5`
