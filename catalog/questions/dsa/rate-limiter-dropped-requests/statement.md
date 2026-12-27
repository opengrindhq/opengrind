A service receives requests at times given in whole seconds. The list `timestamps` holds one time per request, sorted from earliest to latest. Times can repeat.

The service allows:

- at most 3 requests in any 1-second window,
- at most 20 requests in any 10-second window,
- at most 60 requests in any 60-second window.

<figure data-figure="question"></figure>

Take the requests in list order. For a request at time `t`, a window of `w` seconds covers the times from `t - w + 1` to `t`. Its count is this request plus every earlier request in the list whose time is in the window. Dropped requests count too.

A request is dropped if any of its three counts is over the limit.

Return how many requests are dropped.

## Constraints

- `1 <= timestamps.length <= 10^5`
- `0 <= timestamps[i] <= 10^9`
- `timestamps` is sorted in nondecreasing order
