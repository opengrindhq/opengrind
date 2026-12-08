## Pattern

A run of fixed length that moves one step at a time around a circle, keeping its total up to date.

## Key insight

Two neighbouring runs share all but two entries. Moving from one position to the next costs one addition and one subtraction, not a full new sum. The direction of the key decides which side of the position the run lies on.

## Questions that lead there

1. Which entries are in the run for position 3? Which are in the run for position 4?
2. Between those two runs, which entries stay and which change?
3. How can you turn the total for one run into the total for the next, using only the changed entries?
4. For a negative key, where does the first run start?

## Traps

- **Stopping at the ends of the list.** Ask what comes after the last position. Let them run `wrap-forward`.
- **Ignoring the sign of the key.** Ask which way a negative key looks. Let them run `rising-back`.

## Prerequisites

- Sums over a range of an array.
- Indexes that wrap around with a remainder.
