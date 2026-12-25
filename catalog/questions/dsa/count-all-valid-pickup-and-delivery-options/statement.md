There are `n` orders, numbered from 1. Each order has two events: its pickup and its delivery.

A *sequence* lists all `2n` events in some order, each exactly once. It is *valid* when every pickup comes before the delivery of the same order. Events of other orders may come between the two.

<figure data-figure="question"></figure>

Return the number of valid sequences. It can be very large, so return its remainder after dividing by `10^9 + 7`.

## Constraints

- `1 <= n <= 500`
