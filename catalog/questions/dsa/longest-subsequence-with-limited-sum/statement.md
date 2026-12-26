You are given a list of positive integers `nums` and a list of limits `queries`.

A **subsequence** of `nums` is what is left after deleting any of its elements, possibly none or all of them. The rest keep their order, and they don't have to be next to each other.

For each limit, find the length of the longest subsequence whose sum is at most that limit. A sum equal to the limit is allowed. If not even one number fits, the length is 0.

Return the lengths as a list, in the same order as `queries`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length, queries.length <= 1000`
- `1 <= nums[i], queries[i] <= 10^6`
- Values may repeat in both lists.
