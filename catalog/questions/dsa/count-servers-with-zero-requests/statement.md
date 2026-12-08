There are `n` servers numbered `1` to `n`. The list `logs` records requests: `logs[i] = [server_id, time]` means server `server_id` received a request at time `time`. A server can receive many requests, including several at the same time.

You also get a window length `x` and a list of query times `queries`. For a query time `q`, the window covers every time from `q - x` to `q`, both ends included.

For each query, count the servers that received no request at any time inside its window. Return these counts in the same order as `queries`.

## Constraints

- `1 <= n <= 10^5`
- `1 <= logs.length <= 10^5`
- `logs[i].length == 2`
- `1 <= logs[i][0] <= n`
- `1 <= logs[i][1] <= 10^6`
- `1 <= x <= 10^5`
- `1 <= queries.length <= 10^5`
- `x < queries[i] <= 10^6`
