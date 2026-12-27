A rate limiter guards a function that must not run too often. In Python it is often wrapped around the function as a decorator. Before each call, the wrapper asks the limiter whether the call may run now. You write only the limiter.

Write a class `RateLimiter`:

- `RateLimiter(max_calls, window)` makes a limiter that allows at most `max_calls` calls in any `window` seconds.
- `allow(time)` is asked once for each call, with the current time in whole seconds. It returns `true` if the call may run and `false` if it is rejected.

<figure data-figure="question"></figure>

A call at time `t` is allowed when fewer than `max_calls` earlier calls count against it. An earlier call counts when both of these hold:

- It was allowed. A rejected call never counts.
- Its time is after `t - window`. A call exactly `window` seconds old no longer counts.

Times never go down from one call to the next, but several calls can share the same second. Each allowed one counts.

## Constraints

- `1 <= max_calls <= 100000`
- `1 <= window <= 10^9`
- `0 <= time <= 10^9`
- At most 100000 calls to `allow`
