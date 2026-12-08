A plane has `n` seats. Passenger `i` holds the ticket for seat `i`, for every `i` from 1 to `n`.

Passenger 1 has misplaced the ticket and walks to a seat chosen uniformly at random from all `n` seats, their own included.

Passengers 2 through `n` then board one at a time. Each one goes to their assigned seat when it is free. When that seat is already taken, they choose uniformly at random among the free seats.

Return the probability that passenger `n` ends up in their assigned seat.

## Constraints

- `1 <= n <= 10^5`
