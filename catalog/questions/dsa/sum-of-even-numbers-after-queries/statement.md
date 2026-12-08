An array of integers `nums` is updated through a sequence of operations described by `queries`.

Each query is a pair `[val, index]`. For each query in order, increase `nums[index]` by `val`, and then find the sum of all elements in `nums` that are currently even (the sum is 0 when none are even). Each update stays in `nums` for the later queries.

Return a list of integers containing the sum of even elements after each update.

## Constraints

- `1 <= nums.length <= 10^4`
- `-10^4 <= nums[i] <= 10^4`
- `1 <= queries.length <= 10^4`
- `-10^4 <= queries[i][0] <= 10^4`
- `0 <= queries[i][1] < nums.length`
