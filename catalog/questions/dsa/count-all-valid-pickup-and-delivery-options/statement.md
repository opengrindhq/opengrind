There are `n` orders. Order `i` has one pickup event and one delivery event.

A sequence is a listing of all `2n` events, with each event appearing exactly once. A sequence is *valid* when, for every order, its pickup appears before its own delivery. Events from different orders can be interleaved in any way, as long as every pickup comes before its delivery.

Count the valid sequences. Return the count modulo `10^9 + 7`.

## Constraints

- `1 <= n <= 500`
