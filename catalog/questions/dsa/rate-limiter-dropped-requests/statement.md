Requests reach a service with timestamps in whole seconds. The list `timestamps` holds one entry per request, sorted from earliest to latest. Equal times can repeat.

The service checks each request against three limits:

- at most 3 requests in any 1-second window,
- at most 20 requests in any 10-second window,
- at most 60 requests in any 60-second window.

A window of length `w` that ends at time `t` covers the times from `t - w + 1` up to `t`. For a request at time `t`, count the requests in each window ending at `t`, including the request itself. Every earlier request counts, whether it was dropped or not. A request is dropped if any of the three counts is over its limit.

Return how many requests are dropped.

## Constraints

- `1 <= timestamps.length <= 10^5`
- `0 <= timestamps[i] <= 10^9`
- `timestamps` is sorted in nondecreasing order
