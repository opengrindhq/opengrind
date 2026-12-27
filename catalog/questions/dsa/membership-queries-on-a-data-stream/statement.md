Integers arrive in a stream, one at a time. Between arrivals, you are asked whether a given integer has arrived yet.

Build a class `StreamSet`:

- `StreamSet()` starts with an empty stream.
- `add(value)` records that `value` has arrived. If it has arrived before, nothing changes.
- `contains(value)` returns true if `value` was added by an earlier call, and false otherwise. Asking about a value does not record it.

<figure data-figure="question"></figure>

## Constraints

- At most 100,000 calls in total, including the constructor.
- `-10^9 <= value <= 10^9`
