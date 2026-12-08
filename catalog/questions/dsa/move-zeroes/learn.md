## Pattern

One pass that keeps a boundary between the part that is finished and the part still to read.

## Key insight

Non-zero values only ever need to move forward, and their order must stay the same. So you can copy them forward in one pass, and the spaces left at the end are zeros.

## Questions that lead there

1. Which values have to keep their order, and which values need to change position?
2. If you copy a non-zero value forward, which place is it written to?
3. After the last non-zero value is copied, what do you know about the places after it?
4. How many times is each place written?

## Traps

- **Stopping the zero fill early.** Ask: "Which places did you set, and which did you leave alone?" Let them run `one-short-trap`.
- **Swapping across the list.** Ask what happens to the order of the values that get swapped. Let them run `order-trap`.
- **Forgetting the list must change.** Ask whether returning a new list changes the one you were given. Let them run `typical-mix`.

## Prerequisites

- Walking a list with an index.
- Why swapping and copying change the order of values differently.
