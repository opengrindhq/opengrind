Build a counter that says how many requests came recently.

Implement the class `RecentCounter`:

- `RecentCounter()` starts with no requests.
- `ping(t)` records one request at time `t`, in milliseconds. It returns how many requests arrived from `t - 3000` to `t`, both ends included. The new request counts too.

Each call to `ping` uses a strictly larger `t` than the call before it.

The picture shows the fourth example: its requests, and the range its last ping asks about.

<figure data-figure="question"></figure>

## Constraints

- `1 <= t <= 10^9`
- At most `10^4` calls are made to `ping`.
