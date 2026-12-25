## Pattern

One pass that keeps the start of the current run. The run grows while each new value matches the one two places back, and restarts one place before a mismatch.

## Key insight

A new value only has to equal the value two places back. On a mismatch, every start from the current run's start up to that earlier value stops at the same place. The value just before the new one comes after it, and any two values fit, so the next run starts there.

## Questions that lead there

1. Show `question`. Which positions must hold equal values, and how far apart are they?
2. So when a run grows by one value, which single value do you compare it with? What about the second value of a run?
3. How would you find the longest run with no cleverness at all? Show `every-start`, then step through it.
4. Look at the red cells. What did several starts find out again?
5. Which is the first start that gets past the mismatch, and why?
6. So what do you need to remember as you read the values once? Show `one-pass`, then step through it.
7. What if the longest run begins after a mismatch? Show `after-restart`, then step through it.
8. What goes wrong if the next run starts at the new value itself? Show `late-restart`, then step through it.
9. Can a run hold one repeated value? Show `equal-values`, then step through it.

## Traps

- **Treating equal neighbours as a mismatch.** Ask: "Do five equal values follow the rule?" Let them run `all-equal`.
- **Starting the next run at the new value.** Ask: "Which value before it still fits with it?" Let them run `pair-start-trap`.
- **Stopping at the first mismatch.** Ask: "Could a longer run come later?" Let them run `late-switch-run`.
- **Returning the last run.** Ask: "Is the run at the end always the longest?" Let them run `example-1`.
- **Starting the best length at 0.** Ask: "How many comparisons does an array of one value make?" Let them run `example-3`.

## Prerequisites

- Reading an array by position and comparing values a fixed distance apart.
- Keeping the best value seen so far.
