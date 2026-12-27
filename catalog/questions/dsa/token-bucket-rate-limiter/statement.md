A bucket holds tokens, and each request needs one token. Decide which requests are allowed.

- The bucket holds at most `capacity` tokens. It is full at time 0.
- Tokens come back at a steady `refill_per_second` tokens each second, a part of a token at a time. A full bucket gains nothing.
- A request is allowed when the bucket holds at least one whole token. It takes one token.
- Otherwise the request is denied, and the bucket does not change.

Parts of a token add up. If 0.6 of a token is in the bucket and 0.4 more comes back, that is one whole token.

<figure data-figure="question"></figure>

You are given `timestamps`, the request times in milliseconds, in order. Several requests can come at the same time, and they are handled in the order given. Return a list with one boolean for each request: `true` if it is allowed, `false` if it is denied. With no requests, return an empty list.

## Constraints

- `1 <= capacity <= 1000`
- `1 <= refill_per_second <= 1000`
- `0 <= timestamps.length <= 100000`
- `0 <= timestamps[i] <= 10^9`
- `timestamps` is sorted in non-decreasing order
