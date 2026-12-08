## Pattern

Simulation: build each row directly from its length, then fix the two ends.

## Key insight

Row `i` has `i` tables. Every row is the same shape: 1 at each end, 2 in the middle. So nothing needs searching or counting across rows. Each row can be written straight from its length.

## Questions that lead there

1. How many tables does row 4 have? Which ones are 1?
2. What is the middle of row 2? Is there one?
3. What is special about row 1, where the first table is also the last?
4. If you fill row `i` with 2s, which positions must change?
5. So what does one row need to know about itself?

## Traps

- **Forgetting the single-table row.** Ask what the first and last table are when there is only one. Let them run `single-row`.
- **Putting 2 at the ends.** Ask which tables hold security personnel. Let them run `two-rows`.
- **Off-by-one on the middle.** Ask how many tables sit between the two ends in row 3. Let them run `nine-rows`.

## Prerequisites

- Loops and building strings.
- Thinking about boundary positions, like the first and last index.
