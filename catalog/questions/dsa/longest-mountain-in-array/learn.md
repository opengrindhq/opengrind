## Pattern

One walk along the array, keeping a short record of the piece you are in.

## Key insight

A mountain is a climb followed by a fall, so the walk needs only two counts for the current piece. A flat step, or a new climb after a fall, ends the piece, and the counts start again.

## Questions that lead there

1. Take any peak. What must be true of the values on each side of it?
2. How many steps does the climb to the top take? How many does the fall take?
3. Which kind of step tells you the old mountain is over?
4. What do you need to remember about the current piece, and do you ever need to look back?
5. Could you update the two counts as you walk, and when should you record a length?

## Traps

- **Equal neighbours.** Ask what a flat step means for a strict climb. Let them run `plateau-trap`.
- **A second peak.** Ask what happens to the climb count after a fall. Let them run `twin-peaks`.
- **A slope with no peak.** Ask whether a run that only climbs can be a mountain. Let them run `increasing-ramp`.

## Prerequisites

- Walking an array with an index.
- Keeping a running count and resetting it.
