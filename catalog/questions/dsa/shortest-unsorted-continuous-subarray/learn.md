## Pattern

Two scans, one from each side, each keeping a running extreme: the maximum from the left, the minimum from the right.

## Key insight

When a larger value comes before a smaller one, both must be in the run. So the right end is the last value with a larger one before it, and the left end is the first value with a smaller one after it.

## Questions that lead there

1. Show `question`. Which values would you put in order here? Do the 4 and the 5 count, though they are already in place?
2. How would you find the shortest run with no cleverness at all? Show `every-run`, then step through it.
3. How many runs is that for 10,000 numbers, and what does each one cost?
4. If you had a sorted copy beside the list, how would you see the two ends? Show `compare`, then step through it.
5. Forget the copy. A 6 stands before a 3. Could the run leave out either of them?
6. Walking from the left, what one value do you have to remember to know that something larger came before? Show `right-end`, then step through it.
7. Did that scan mark the 6? Why not?
8. What would you remember if you walked from the right? Show `left-end`, then step through it.
9. Why is sorting between those two ends enough?
10. What happens in each scan when the list is already in order?

## Traps

- **One scan for both ends.** Scanning from the left never marks the larger value that caused the trouble. Ask: "Who is standing in front of the 4?" Let them run `forward-pass-trap`.
- **Stopping at the last drop.** A drop between two neighbours puts both of them in the run, not only the first. Let them run `two-descending`, then `descent-pair`.
- **Trusting neighbours only.** A value can be no smaller than the one just before it and still be in the run. Ask what the last 2 does in 3, 2, 2, 2. Let them run `example-1`.
- **Equal values.** A value equal to the smallest one after it can stay. Ask whether the first 1 has to move. Let them run `equal-at-edge`.
- **A list already in order.** Neither scan marks anything, and the length formula still adds one. Let them run `sorted-with-repeats`.

## Prerequisites

- Arrays and a single pass over them.
- Keeping the largest or smallest value seen so far.
- Knowing what sorting costs.
