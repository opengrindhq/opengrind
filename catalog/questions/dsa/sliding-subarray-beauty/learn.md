## Pattern

A fixed-length sliding window with a counting array: a tally for each value, changed as the window moves and read in order.

## Key insight

The tallies already are the sorted order. A negative can only be one of 50 numbers, so keep the number of copies of each in the current run. Add them up from -50, and the value where the total first reaches x is the beauty.

## Questions that lead there

1. Show `question`. Take the first run of three. Which are its negatives, and which is the 2nd smallest?
2. How would you answer every run with no cleverness at all? Show `sort-runs`, then step through it.
3. Look at the grid. How many values of each run are new, and what happens to the others?
4. When the run moves one place, which value comes in and which goes out?
5. How many different negative values can `nums` hold?
6. Suppose you knew how many copies of each value the run holds. How would you find the 2nd smallest negative without sorting?
7. Where does that walk start, and when does it stop? Show `slide-tally`, then step through it.
8. What does it mean when the walk passes -1 and the total is still below x?
9. What does one move cost now? Does that depend on k?

## Traps

- **Forgetting the value that goes out.** Ask: "Which values do the tallies count now? Are they all inside the run?" Let them run `slide-with-repeats`.
- **Counting each value once.** Ask: "If the same negative shows up twice, how many places does it take?" Let them run `repeats-count-twice`.
- **Walking from the wrong end.** Going from -1 down finds the largest negatives. Ask which negative of the run is the smallest. Let them run `falling-values`.
- **Off-by-one offset.** A list has no place -50, so each value needs a shift. Ask which place -50 should use, and which one -1. Let them run `value-limit-edges`.

## Prerequisites

- A fixed-length window: one value comes in, one goes out.
- Counting copies of a value in an array.
- The cost of sorting, and of doing it once for each run.
