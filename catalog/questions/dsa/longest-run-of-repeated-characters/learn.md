## Pattern

A single pass that measures each run once, at the moment it ends.

## Key insight

The next run starts exactly where the last one ended, so no letter needs a second walk. Runs end from left to right, so a later run that ties should replace the best.

## Questions that lead there

1. Show `question`. Where does each run end, and why there?
2. How would you find the longest run with no cleverness at all? Show `every-start`, then step through it.
3. Two runs here are two letters long. Which one do we return, and what in the comparison decides it?
4. Look down the columns of that grid. Which letters are read by more than one walk?
5. Can a walk that starts inside a run be the longest? Can it tie? Why not?
6. So which starts are worth walking from? Where does the next one come from?
7. You know where the run began and where the letter differs. How long is the run? Show `one-pass`, then step through it.
8. What if only a longer run could replace the best? Show `strict-tie`, then step through it.
9. What ends the last run of the string? Show `last-run-missed`, then step through it.

## Traps

- **Keeping only a longer run.** Ask: "Both runs are one letter long. Which one does the question want?" Let them run `two-letters`.
- **Testing ties only on `example-2`.** Both tied a-runs give the same string, so a wrong pick looks right. Ask for a string whose tied runs use different letters, and let them run `three-tied-triples` with the strict comparison.
- **Forgetting the last run.** Ask: "Which letter tells you this run is over?" Let them run `tail-pair`.
- **Walking from every start.** Ask how many letters that reads when 60,000 in a row are the same. Let them think about `one-long-run`.

## Prerequisites

- Looping over a string with an index.
- Taking a substring from a start and a length.
- Keeping the largest value seen so far.
