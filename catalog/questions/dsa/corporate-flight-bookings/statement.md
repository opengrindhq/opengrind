A company books seats on a row of `n` flights, numbered from 1. Each booking covers a block of consecutive flights, from flight `first` to flight `last` inclusive, and reserves `seats` seats on every flight in that block.

`bookings[i] = [first, last, seats]` describes one booking. Several bookings can cover the same flight, and their seats add up.

Return a list of length `n`, where element `i` (counting from 0) holds the total number of seats reserved on flight `i + 1` across all bookings.

## Constraints

- `1 <= n <= 2 * 10^4`
- `1 <= bookings.length <= 2 * 10^4`
- `bookings[i].length == 3`
- `1 <= first <= last <= n`
- `1 <= seats <= 10^4`
