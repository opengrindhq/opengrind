Each request has a time, given as a whole number. You get the times of all requests in `timestamps`, in any order, and a window size `window`.

A window that starts at time `s` covers every time from `s` up to `s + window`, with both ends included. Pick a window, then count the requests whose times it covers.

Return the largest count that any single window covers.

## Constraints

- `1 <= timestamps.length <= 10^5`
- `0 <= timestamps[i] <= 10^9`
- `0 <= window <= 10^9`
