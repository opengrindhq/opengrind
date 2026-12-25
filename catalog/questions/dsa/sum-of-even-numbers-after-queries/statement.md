You are given a list of integers `nums` and a list of `queries`.

Each query is a pair `[val, index]`. Take the queries in order. For each one, add `val` to `nums[index]`, then find the sum of all the even numbers in `nums`. If no number is even, the sum is 0.

Each change stays in `nums` for the queries after it.

Return a list with the sum found after each query, in order.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^4`
- `-10^4 <= nums[i] <= 10^4`
- `1 <= queries.length <= 10^4`
- `-10^4 <= queries[i][0] <= 10^4`
- `0 <= queries[i][1] < nums.length`
