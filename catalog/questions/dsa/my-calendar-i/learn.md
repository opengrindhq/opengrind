## Pattern

Keep a set of time intervals that never overlap, and check each new one against its neighbours in that order.

## Key insight

Two events overlap only when each one starts before the other ends. Once the bookings are in order by start, a new event can clash only with the booking just before its place or the one just after.

## Questions that lead there

1. Write down exactly when two events share a moment. Is the end moment part of an event?
2. For a new event, which booked events could possibly clash with it?
3. If the bookings are kept in order, where would the new one go?
4. Why is it enough to look at those two neighbours and no others?
5. What do you need to find the neighbours quickly?

## Traps

- **Checking only the start.** Ask what happens when the new event runs past the start of a booking. Let them run `trap-swallows`.
- **Touching events.** Ask whether an event that ends at 20 shares a moment with one that starts at 20. Let them run `touching-end`.
- **Many bookings at one start.** Ask what happens when two events begin at the same time. Let them run `same-start`.

## Prerequisites

- Comparing time intervals and deciding whether two overlap.
- A sorted list, or a tree or map, and the idea of finding a neighbour in it.
