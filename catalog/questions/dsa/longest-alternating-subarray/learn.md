## Pattern

One scan over the list that measures a run, then jumps to its end instead of trying every start inside it.

## Key insight

A start inside a run can't beat that run. From a higher value before the run's end the first step falls, so no run starts there. From a lower value the walk stops at the same place, with fewer values. So go on from the last value of the run.

## Questions that lead there

1. Show `question`. What must the first step of a run be, and what must come after it?
2. How would you find the longest run with no cleverness at all? Show `every-start`, then step through it.
3. Look at the rows for positions 2 and 4. What did the second walk find that the first hadn't?
4. Take a run you have just walked. What happens if you start on one of its higher values?
5. What happens if you start on one of its lower values? Where does that walk stop?
6. So which starts can you skip once a run is measured?
7. Two steps up came in a row and ended the run. Which value should you try as a start next?
8. Show `single-scan`, then step through it. Which rows were never walked, and why is that safe?
9. What if the scan went on one value later? Show `one-past`, then step through it.

## Traps

- **Going on one value past the run.** Ask: "Can the last value of one run be the first value of the next?" Let them run `run-starts-on-break`.
- **Letting a run begin with a step down.** Ask: "Which way must the first step go?" Let them run `trap-down-start`.
- **Accepting a step of any size.** Ask: "Is it enough that the value went up?" Let them run `wide-values`.
- **Returning 0 when there is no run.** Ask: "What should a list that only falls return?" Let them run `decreasing-steps`.
- **Counting one value as a run.** Ask: "How many values does the shortest run have?" Let them run `flat-run`.

## Prerequisites

- Comparing neighbours in an array.
- Keeping the best answer so far in a loop.
