You are given a list of intervals, where each interval `[left, right]` covers every whole number from `left` to `right`, both included. The size of an interval is `right - left + 1`.

You are also given a list of query values. For each query, find the smallest interval that contains the query value, and report its size. If no interval contains the query, report -1.

Return the answers in the same order as the queries.

## Constraints

- `1 <= intervals.length <= 10^5`
- `intervals[i].length == 2`
- `1 <= left <= right <= 10^7` for every interval
- `1 <= queries.length <= 10^5`
- `1 <= queries[j] <= 10^7`
