## Pattern

A window that grows on the right and shrinks on the left, keeping one valid run at a time.

## Key insight

Shrinking a valid run keeps it valid, so the left edge only needs to move forward. Counts for each character make each move a constant-time update.

## Questions that lead there

1. If you try every start and grow each run, how much work is that?
2. If a run is already too wide in distinct characters, which change can fix it?
3. Can the left edge ever need to move backwards?
4. What do you need to know about the characters in the run to decide if it is valid?
5. What must happen to a count when its last copy leaves the run?

## Traps

- **Zero counts left in the map.** Ask: "After the last copy of a letter leaves, is that letter still in the run?" Let them run `stale-counts`.
- **Starting over at the breaking character.** Ask: "Could the best run begin inside the old run?" Let them run `restart-trap`.
- **Case and spaces.** Ask: "Are capital A and small a the same character here?" Let them run `case-matters`.

## Prerequisites

- Arrays and strings indexed by position.
- Hash maps for counting.
