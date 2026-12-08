## Pattern

A window that moves forward with two ends, where the window keeps the largest and smallest values up to date as it changes.

## Key insight

A value that is both older and smaller than a newer value can never be the largest of a run that includes the newer value. So the largest values can be kept in a queue that only drops from the back, and its front is always the answer. The same holds for the smallest values.

## Questions that lead there

1. Take one run of values. What tells you it is too wide?
2. If you add one value on the right, which of the run's extremes can change?
3. Does checking only the neighbouring pairs tell you the whole run is narrow?
4. When the left end moves, what happens to the largest value it passes?
5. Could a value that is smaller and older than a new value ever be the largest later on?
6. So what do you need to remember about the run, and in what order?

## Traps

- **Checking neighbours only.** Ask whether small steps always mean a narrow run. Let them run `steady-climb`.
- **Checking the two ends only.** Ask whether a value in the middle can be out of range. Let them run `ends-trap`.

## Prerequisites

- Arrays and index arithmetic.
- Queues and the front and back of a deque.
- Keeping a running maximum and minimum.
