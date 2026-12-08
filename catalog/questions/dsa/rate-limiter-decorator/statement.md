Design a rate limiter that a Python decorator can use to guard a function. Each call to the guarded function asks the limiter whether it may run now, given the current time in whole seconds. You write only the limiter class; the tests check only the values that `allow` returns, not any decorator.

The limiter allows at most `max_calls` calls in any time window of `window` seconds. A call at time `t` is allowed when fewer than `max_calls` allowed calls have times after `t - window` and up to `t`. A call exactly `window` seconds old no longer counts. Only allowed calls count: a rejected call never counts against later calls.

Write a class `RateLimiter` with the constructor `RateLimiter(max_calls, window)` and a method `allow(time)`. `allow` returns `true` when the call runs and `false` when it is rejected. Calls come in time order, so each `time` is at least as large as the one before.

## Constraints

- `1 <= max_calls <= 100000`
- `1 <= window <= 10^9`
- `0 <= time <= 10^9`, and times never decrease from one call to the next
- At most 100000 calls to `allow`
