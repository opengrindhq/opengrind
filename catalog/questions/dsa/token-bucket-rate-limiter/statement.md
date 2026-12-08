Build a rate limiter using the token bucket algorithm.

A bucket holds tokens. It starts full, with `capacity` tokens. A request takes one token when the bucket has at least one, and is allowed. When the bucket is empty, the request is denied and the bucket does not change.

Tokens come back over time at `refill_per_second` tokens per second. They return steadily, but the bucket never holds more than `capacity` tokens. Partial tokens add up: 0.6 of a token plus 0.4 of a token later makes one whole token that a request can use.

You are given the request times in milliseconds, in order. Return one boolean per request: true if the request is allowed, false if it is denied.

## Constraints

- `1 <= capacity <= 1000`
- `1 <= refill_per_second <= 1000`
- `0 <= timestamps.length <= 100000`
- `0 <= timestamps[i] <= 10^9`
- `timestamps` is sorted in non-decreasing order
