A single-threaded CPU runs a program made of `n` functions, numbered `0` to `n - 1`. A function can call another function, and it can call itself.

The CPU keeps the running calls in order. When a function starts, it goes on top. When it ends, it comes off. The function on top is the one running at that moment, and the others below it are waiting for their calls to finish.

Each event is written as a log `"id:start:time"` or `"id:end:time"`. A start log means the function began at the start of that time unit. An end log means it finished at the end of that time unit. So `"0:start:3"` followed by `"0:end:3"` runs for one time unit, and `"0:start:0"` followed by `"0:end:2"` runs for three.

A function's exclusive time is the total time it spends on top, not counting the time spent in calls it makes.

Return an array where entry `i` is the exclusive time of function `i`.

## Constraints

- `1 <= n <= 100`
- `1 <= logs.length <= 500`
- Each log has the form `"id:start:time"` or `"id:end:time"`, with `0 <= id < n` and `0 <= time <= 10^9`.
- The logs are in the order they happened, and their times never go down.
- No two start logs share a time, and no two end logs share a time. A start log never comes right after an end log with the same time.
- Every start log has a matching end log later on, in the usual nested order.
