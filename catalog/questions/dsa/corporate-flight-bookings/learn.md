## Pattern

When many ranges each add the same amount to a span of positions, record only where the change starts and where it stops, and then sweep once.

## Key insight

A booking only changes the answer at two places: where it starts and just past where it ends. Carrying a running total across the flights applies every change in between without visiting each flight once per booking.

## Questions that lead there

1. If each booking filled its flights one by one, how much work would that be?
2. Which flights does a single booking change, and which flights does it leave alone?
3. Could you record only where a booking's effect begins and where it ends?
4. Where does the effect end, exactly: at the last flight, or just after it?
5. How would you turn those recorded changes back into one seat count per flight?

## Traps

- **Taking the seats back at last instead of last + 1.** Ask: "Does the last flight of a booking still get its seats?" Let them run `end-early-trap`.
- **Sizing the list to n.** Ask what happens to a booking that ends at the last flight. Let them run `full-range`.

## Prerequisites

- Arrays and indexing with inclusive and exclusive ends.
- Summing values while walking left to right.
