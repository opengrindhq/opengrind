## Pattern

Two sources of answers: a heap of seats that were given back, and a counter for seats nobody has taken yet.

## Key insight

Every seat nobody has taken is above every seat that has been taken before. So the lowest free seat is either the smallest given-back seat or the counter. Only the given-back seats need to be kept in order.

## Questions that lead there

1. Which seats are free when the manager starts? Which seat does the first reservation take?
2. After a seat is given back, when can it be the lowest free seat?
3. Could a free seat ever be lower than a seat that has been handed out before? Why or why not?
4. Which structure gives you the smallest of a changing set quickly?
5. How do you track seats that nobody has taken yet, without storing them all?

## Traps

- **Last given back first.** Ask: "If seats 1 and 3 come back in that order, which one is lower, and which one would a stack return?" Let them run `give-back-order-trap`.
- **Moving the counter back.** Ask: "Seat 2 is given back while seat 3 is still taken. If the counter of untouched seats goes back to 2, where does it go next?" Let them run `rewind-trap`.

## Prerequisites

- Heaps (priority queues): push a value, and pop the smallest.
- Keeping state in a class across several calls.
