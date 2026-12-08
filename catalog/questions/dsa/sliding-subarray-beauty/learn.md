## Pattern

A fixed-length run scan where each answer depends on a small, bounded set of values.

## Key insight

Negative values only span fifty possible sizes, so there is no need to sort. Keep a tally of how many copies of each value sit in the current run. When the run moves one place, one value arrives and one leaves, so only two tallies change. To answer, walk the negative tallies from the most negative upward and stop once the running total reaches x.

## Questions that lead there

1. Write the brute force for one run. What does it do with the negatives, and how often does it repeat that work?
2. When the run moves one place right, which values are different from the run before?
3. How many different negative values can nums hold? Does that limit help you?
4. If you knew how many copies of each value sit in the run, how would you find the x-th smallest negative?
5. In what order should that walk visit the values, and where should it stop?
6. What does moving the run cost now, compared with sorting it again?

## Traps

- **Dropping repeats.** The candidate keeps each negative value once, as a set. Ask: if the same negative shows up twice in a run, how many places does it take in the ranking? Let them run `repeats-count-twice`.
- **Walking from the wrong end.** The candidate walks the tallies from -1 upward, which finds the largest negatives. Ask which negative in the run is the smallest. Let them run `falling-values`.
- **Stale tallies.** The candidate adds the value that arrives but never takes away the one that leaves. Ask what the tallies still say about values outside the run. Let them run `mixed-signs`.
- **Off-by-one offset.** The candidate stores each value at the wrong index, so the edge values land in the wrong place. Ask which tally index the value -50 should use. Let them run `value-limit-edges`.

## Prerequisites

- Fixed-length scans over an array, and how to update a total when one element enters and another leaves.
- Frequency tallies, and how to read the k-th value from them.
- Estimating a brute force's cost from the number of runs and the size of each run.
