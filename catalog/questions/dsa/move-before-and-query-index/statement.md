You are given an array `values` of distinct integers, and a list of queries to process in order. Each query is one of two kinds:

- `[1, u, v]` is a move. Take the value `u` out of the array and place it immediately before the value `v`. Both `u` and `v` are in the array at that time, and `u` is not `v`.
- `[2, i]` is a read. Record the value at index `i`, counting from 0, in the array as it is at that moment.

Process the queries in order. Return the recorded values in the order the read queries appear. If there are no read queries, return an empty list.

## Constraints

- `2 <= values.length <= 2000`
- `1 <= values[i] <= 10^9`, and all values are distinct
- `1 <= queries.length <= 2000`
- Each move query is `[1, u, v]` with `u` and `v` in the array and `u != v`
- Each read query is `[2, i]` with `0 <= i < values.length`
