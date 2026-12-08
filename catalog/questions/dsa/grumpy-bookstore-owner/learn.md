## Pattern

A fixed-length run slides across the day. Work out what each move changes, and keep one running total instead of adding the run again each time.

## Key insight

Moving the run one minute to the right adds one minute and drops one minute. Calm minutes never change, so only the grumpy minutes at the two ends of a move affect the gain.

## Questions that lead there

1. Which visitors are happy whatever the owner does?
2. For one run, which minutes change the total, and which do not?
3. How many different runs are there over the whole day?
4. When the run moves one minute, what enters and what leaves?
5. Can you keep one running number instead of adding each run again?

## Traps

- **A run one minute short.** Ask how many minutes the technique keeps the owner calm. Let them run `run-one-short-trap`.
- **The busiest run.** Ask whether the busiest run gains the most from the technique. Let them run `total-visitors-trap`.
- **Counting twice.** Ask which minutes inside the run were already counted as calm. Let them run `double-count-trap`.
- **Every run tying.** When all runs tie, any of them gives the same answer. Let them run `even-split-tie` and check.

## Prerequisites

- Arrays and a single pass over them.
- Running totals, and adding and removing one value at a time.
