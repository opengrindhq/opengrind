You are given a list `intervals` and a list `queries`. Each interval `[left, right]` covers every integer from `left` to `right`, both ends included. Its size is `right - left + 1`.

For each query, find the smallest interval that contains it, and report the size of that interval. If no interval contains the query, report `-1`.

Return one answer per query, in the order the queries were given. The intervals and the queries come in any order, and both may hold repeats.

The picture below shows the first example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= intervals.length <= 10^5`
- `intervals[i].length == 2`
- `1 <= left <= right <= 10^7` for every interval
- `1 <= queries.length <= 10^5`
- `1 <= queries[j] <= 10^7`
