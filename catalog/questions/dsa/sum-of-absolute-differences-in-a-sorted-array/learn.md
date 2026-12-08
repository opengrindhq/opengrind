## Pattern

A sorted array means every value is either below or above the one you are looking at. Split the sum at that point and keep running totals for each side.

## Key insight

In sorted order the sign of each difference is fixed. The left side contributes a count times the value minus a sum, and the right side contributes a sum minus a count times the value. Keep the sums as you move along, and each answer costs constant time.

## Questions that lead there

1. For one position, which differences are positive and which are negative?
2. If you know how many values lie to the left and their total, what does the left side add up to?
3. What is the right side's total if you already know the whole array's total?
4. Moving one position to the right, what changes on each side?
5. Could you do the job for all positions in one pass?

## Traps

- **Dropping repeated values.** Ask what happens when two positions hold the same number. Let them run `dedupe-trap`.
- **Adding signed differences.** Ask whether a value below a position and a value above it can cancel. Let them run `signed-sum-trap`.

## Prerequisites

- Arrays and a single left-to-right pass.
- Absolute value, and why a sorted array fixes its sign.
