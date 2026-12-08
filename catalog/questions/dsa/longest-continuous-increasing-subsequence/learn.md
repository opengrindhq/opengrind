## Pattern

One pass that keeps the length of the current run, and remembers the best one.

## Key insight

Whether a value continues the run depends only on the value just before it. So you never need to look back at an earlier start. A single counter that grows or resets is enough.

## Questions that lead there

1. If you start at position 0 and the run breaks at position 3, where should you look next?
2. What do you already know about the runs that start at positions 1 and 2?
3. Does a value far to the left of the current one matter for whether it continues the run?
4. What should the count be when a new run begins?
5. Does a value equal to the one before it continue the run?
6. How many times do you need to read each value?

## Traps

- **Comparing with the wrong value.** Ask: "Must each value be bigger than the one right before it?" Let them run `compare-to-run-start`.
- **Equal values.** Ask what the statement says about two equal values in a row. Let them run `flat-run`.
- **Starting the best at zero.** Ask what the answer is for a single value. Let them run `one-element`.

## Prerequisites

- Looping over an array with an index.
- Comparing neighbouring values.
