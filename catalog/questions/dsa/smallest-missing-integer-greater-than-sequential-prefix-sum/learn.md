## Pattern

Measure one fixed stretch at the start of the input, then search upward from the measured value for something the input lacks.

## Key insight

Only the first stretch sets the starting point, so later parts of the list don't matter. The answer is the first value at or above the sum that the list does not hold. The list can hold only so many values, so the upward search is short.

## Questions that lead there

1. Which numbers does the question measure, and where do they start?
2. Once the stretch ends, what do you do with its sum?
3. If the sum itself is in the list, which numbers could be next?
4. How can you tell quickly whether a value is in the list?
5. How many values could the upward search pass before it finds a gap?

## Traps

- **Using the longest stretch anywhere.** Ask which stretch the question measures. Let them run `later-longer-run`.
- **Stepping up only once.** Ask what happens when the values just above the sum are in the list too. Let them run `skip-present-run`.

## Prerequisites

- Walking a list and comparing each value with the one before.
- Using a set for quick membership checks.
