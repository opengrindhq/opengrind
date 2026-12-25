A list of numbers is **special** when, in every two neighbouring numbers, one is even and the other is odd. A single number on its own is always special.

You are given an array of positive integers, `nums`, and a list of `queries`. Each query is a pair `[left, right]` of indices, counted from 0. It asks about the part of `nums` from index `left` to index `right`, with both ends included.

For each query, decide whether that part is special. Return a list of booleans, one per query, in the order of the queries.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^5`
- `1 <= queries.length <= 10^5`
- `queries[i].length == 2`
- `0 <= queries[i][0] <= queries[i][1] <= nums.length - 1`
