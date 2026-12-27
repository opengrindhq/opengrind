A plane has `n` seats and `n` passengers. Seat `i` belongs to passenger `i`, for every `i` from 1 to `n`.

The passengers board one at a time, in order, from 1 to `n`:

- Passenger 1 has lost their ticket. They sit in a seat picked uniformly at random from all `n` seats, their own included.
- Each passenger after that sits in their own seat if it is free. If it is taken, they pick uniformly at random from the free seats.

Return the probability that passenger `n` sits in their own seat.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 10^5`
