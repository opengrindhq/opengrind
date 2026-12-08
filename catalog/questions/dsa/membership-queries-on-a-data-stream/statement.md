Build a class `StreamSet` that handles a stream of integers, one call at a time.

`StreamSet()` starts with an empty stream.
`add(value)` records that `value` has arrived.
`contains(value)` returns true if `value` has arrived at some earlier call, and false otherwise.

Calls happen in the order given. A query only sees arrivals made before it. Adding a value that has already arrived changes nothing.

## Constraints

- At most 100,000 calls in total, including the constructor.
- `-10^9 <= value <= 10^9`
