There are `n` flights in a row, numbered from 1 to `n`. Each booking is a list `[first, last, seats]`. It reserves `seats` seats on every flight from `first` to `last`, both included.

Several bookings can cover the same flight, and then their seats add up. The bookings come in no particular order.

Return a list of length `n` with the total number of seats reserved on each flight, starting with flight 1. A flight that no booking covers has 0.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 2 * 10^4`
- `1 <= bookings.length <= 2 * 10^4`
- `bookings[i].length == 3`
- `1 <= first <= last <= n`
- `1 <= seats <= 10^4`
