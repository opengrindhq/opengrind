Build a counter for requests. The class `RecentCounter` starts with no requests. Its method `ping(t)` records a request that arrives at time `t`, in milliseconds, and returns how many requests arrived in the inclusive range from `t - 3000` to `t`. The new request counts too.

Each call to `ping` uses a time strictly larger than the time used by the call before it.

## Constraints

- `1 <= t <= 10^9`
- At most `10^4` calls are made to `ping`.
