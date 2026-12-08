You are given an array of positive integers `nums` and a list of limits `queries`.

A subsequence of `nums` is what remains after deleting any number of elements (possibly none or all) while keeping the others in their original order.

For each limit in `queries`, find the maximum length of a subsequence of `nums` whose elements add up to at most that limit. An empty subsequence has a sum of 0 and a length of 0.

Return a list containing the result for each query in order.

## Constraints

- `1 <= nums.length, queries.length <= 1000`
- `1 <= nums[i], queries[i] <= 10^6`
