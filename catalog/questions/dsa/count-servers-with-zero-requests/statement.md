There are `n` servers, numbered `1` to `n`. The list `logs` holds their requests, in any order: `logs[i] = [server_id, time]` means that server `server_id` received a request at time `time`. A server can receive many requests, even several at the same time, or none at all.

You also get a window length `x` and a list of query times `queries`, in any order. For a query time `q`, the window covers every time from `q - x` to `q`, both ends included.

For each query, count the servers that received no request inside its window. Return the counts in the same order as `queries`.

The picture shows the requests of the fourth example. Its first query is at time 11 and `x` is 3, so the window covers times 8 to 11.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 10^5`
- `1 <= logs.length <= 10^5`
- `logs[i].length == 2`
- `1 <= logs[i][0] <= n`
- `1 <= logs[i][1] <= 10^6`
- `1 <= x <= 10^5`
- `1 <= queries.length <= 10^5`
- `x < queries[i] <= 10^6`
