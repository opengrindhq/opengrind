A program has `n` functions, numbered `0` to `n - 1`, and runs on a CPU that does one thing at a time. A function can call another function, or itself. While the call it made runs, the caller waits.

You are given `logs`, the starts and ends of all calls in the order they happened. Each log is a string `"id:start:time"` or `"id:end:time"`:

- A start log means the function began at the beginning of that unit of time.
- An end log means it finished at the end of that unit of time.

So `"0:start:3"` followed by `"0:end:3"` is one unit, and `"0:start:0"` followed by `"0:end:2"` is three.

A function's exclusive time is the total time it runs itself, over all its calls. Time spent waiting for a call it made doesn't count, even when it called itself: that time belongs to the inner call.

Return an array where entry `i` is the exclusive time of function `i`. A function that never runs has `0`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 100`
- `1 <= logs.length <= 500`
- `0 <= id < n` and `0 <= time <= 10^9`
- Times never go down from one log to the next.
- No two start logs share a time, and no two end logs share a time. A start log never comes right after an end log with the same time.
- Every start log has a matching end log later on, and a call ends only after every call it made has ended.
- There can be time when no function is running.
