## Pattern

One pass over neighbouring pairs, keeping the best and worst value seen so far.

## Key insight

A slope can be compared without dividing. With positive runs, comparing two slopes is the same as comparing two cross products, which are exact whole numbers. Division can round two different slopes to the same value, so the comparison has to avoid it.

## Questions that lead there

1. How many slopes does a list of `n` points give?
2. Which two numbers describe one slope, and what happens when the run is negative?
3. If you divide, can two different slopes ever look equal? When would that happen?
4. How can you decide that one slope is larger than another using only multiplication?
5. When two slopes are equal, which pair should you keep?

## Traps

- **Dividing to get decimals.** Ask: "Can two different fractions with big denominators round to the same decimal?" Let them run `float-trap`.
- **Replacing on ties.** Ask: "The task says the first pair. What does your comparison do when two slopes are equal?" Let them run `collinear-four`.
- **Forgetting the sign of the run.** Ask: "If the run is negative, which way does your comparison go?" Let them run `leftward-run`.

## Prerequisites

- Reading a list in one pass and keeping running records.
- Rise over run as the slope of a line.
- Multiplying integers without overflow in the language you are using.
