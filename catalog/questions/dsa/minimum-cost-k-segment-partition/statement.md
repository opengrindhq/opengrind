You are given a sequence of `task_ids` and an integer `k`. Split the sequence into exactly `k` consecutive, non-empty segments.

The cost of one segment is found like this: for each distinct value in the segment, take the distance between its first and last positions inside that segment (last position minus first position). A value that appears once adds 0. The segment's cost is the sum over its distinct values. The cost of a split is the sum of the costs of its segments.

Return the minimum cost over all ways to split the sequence into exactly `k` segments.

## Constraints

- `1 <= len(task_ids) <= 300`
- `1 <= k <= len(task_ids)`
- `0 <= task_ids[i] <= 10^9`
