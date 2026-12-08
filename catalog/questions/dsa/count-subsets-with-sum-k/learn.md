## Pattern

Count the ways to reach each total, one value at a time. Each new value either joins the subsets already counted or is skipped.

## Key insight

For a total `s`, the ways after adding a value equal the old ways for `s` (value skipped) plus the old ways for `s` minus the value (value included). Only the counts from before the value are needed, so one table of totals covers every subset.

## Questions that lead there

1. How many subsets of a one-value array reach each total?
2. Add a second value. Which totals gain new subsets, and from what?
3. When you add a value, which old counts do you read? Which of them must not have changed yet?
4. Two positions can hold the same value. Do they give one subset or two?
5. What does the table look like after the last value, and which entry is the answer?

## Traps

- **Merging equal values.** Ask: "Are two 2s at different positions the same subset?" Let them run `duplicates-trap`.
- **Using a value twice.** Ask: "Can a single position be in one subset twice?" Let them run `reuse-trap`.
- **Nothing reaches the target.** Ask: "What should the count be when no subset adds up?" Let them run `no-room`.
- **Huge counts.** Ask: "Can the count fit in a 64-bit integer at 100 values?" Let them run `large-ones`.

## Prerequisites

- Arrays and loops over values.
- Seeing a count as a sum over smaller cases.
- Modular arithmetic at a basic level.
