## Pattern

Simulation that jumps from event to event: update the state only when a request arrives. For a bucket this is called a token bucket with lazy refill.

## Key insight

Between two requests nobody takes a token, so the level only rises steadily or rests at full. One sum, trimmed to the capacity, brings the bucket up to date.

## Questions that lead there

1. Show `question`. Three requests come at 5 ms. How many of them can pass?
2. How could you always know the level, with no cleverness at all?
3. How many updates is that for two requests a billion milliseconds apart?
4. Show `one-gap` up to the two requests. What can change the level while nobody asks?
5. When does the level stop rising? Show the climb, then the full bucket.
6. So which facts do you need to work out the level at the next request?
7. How would you count 0.6 of a token without decimals?
8. Show `one-update`, then step through it. At 8 ms the request is denied. What happens to the 600 it found?
9. Which two values must be stored after each request?
10. What if the refill were never trimmed? Show `no-brim`, then step to the last request.

## Traps

- **No limit on the refill.** After a long wait the count goes far above the capacity, and a whole burst passes. Let them run `long-idle-trap`: the last request should be denied.
- **Trimming too late.** Trimming after the token is taken still lets one request too many through. Let them run `long-idle-trap` again, or `example-4`, where the third request at 5 ms passes by mistake.
- **Dropping the parts of a token.** Rounding the refill down to whole tokens at each request loses the 0.6 and then the 0.4. Let them run `example-4`: the request at 10 ms is denied by mistake.
- **Moving the time only when a request is allowed.** The refill found by a denied request is then earned twice. Let them run `rate-limited-stream`: the request at 1600 ms passes by mistake.
- **Taking a token without checking.** The count goes below zero, and later requests pay the debt. Let them run `example-1`: the first request at 1000 ms is denied by mistake.
- **32-bit counts.** In C++ and Java, a wait of a billion milliseconds at 1000 tokens a second overflows. Let them run `value-limits`: the last two requests are denied by mistake.

## Prerequisites

- Arrays and a single pass over them.
- Working out an amount from a rate and a time.
