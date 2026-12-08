## Pattern

Track one quantity that changes at a few known points, and check it at every point it can change.

## Key insight

Passengers only come on and go off at a trip's two ends. So the load changes only at those kilometres. Record each change where it happens, and one running total gives the load everywhere on the road.

## Questions that lead there

1. Who is in the car at kilometre 2? How do you know?
2. Which kilometres can the load change at? Do you need to look at the others?
3. If someone gets off at kilometre 4 and another gets on there, is the car over capacity at that moment?
4. How could you record every boarding and every drop-off in one pass over the trips?
5. Once the changes are recorded, how do you get the load at each kilometre?

## Traps

- **Overlapping trips.** Each trip fits alone, but the two together don't. Let them run `overlap-pair`.
- **Counting seats as used forever.** Ask what happens to a seat after its passengers get off. Let them run `sum-only-trap`.
- **Counting the drop-off too.** Ask whether someone who is getting off at a kilometre is still in the car there. Let them run `touching-stops`.
- **Two trips that start at the same kilometre.** Both groups board together, so the seats must cover them both. Let them run `zero-start-over`.

## Prerequisites

- Arrays and a single pass over them.
- Running totals.
