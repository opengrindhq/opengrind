## Pattern

A difference array over the rotations: mark where each entry's blocked run starts and ends, then add the marks up from left to right.

## Key insight

An entry with value v loses its point at positions 0 to v - 1. Each rotation moves it one position earlier, so exactly v rotations block it, one after another, and the last of them is its own index. Two marks record a run, or four if it wraps. The rotation that blocks the fewest entries scores the most.

## Questions that lead there

1. Show `question`. Why does each green entry score, and why don't the others?
2. How would you find the best rotation with no cleverness at all? Show `score-each-rotation`, then step through it.
3. How many comparisons is that for 100,000 entries?
4. Now follow one entry. What happens to its position when we rotate by one more? What happens after position 0?
5. An entry has the value 4. At which positions does it lose its point? How many rotations put it there?
6. Which rotation puts the entry at index i at position 0? So where does its run of blocked rotations end?
7. Show `blocked-runs`, then step through it. Before the third step, ask which rotations block the 4 at index 2.
8. We want the number of blue cells in every column. Why is it too slow to shade them all?
9. Going from left to right, where does a run change the count, and by how much? What about a run that wraps?
10. Show `mark-the-runs`, then step through it. Before the second step, ask which four boxes change.
11. How do you get each column's count back from the marks? Show `add-up`, then step through it.
12. What if we skipped the runs that wrap? Show `wrap-dropped`.

## Traps

- **Dropping the runs that wrap.** Ask which rotations block the 3 at index 0 of 3, 3, 0, 1. Let them run `trap-wrapping-run`.
- **Ending a run one rotation early.** Rotation i still blocks the entry at index i, so the 1 comes off at i + 1. Let them run `two-entries`.
- **Keeping the later rotation on a tie.** Ask what the answer is when every rotation scores the same. Let them run `all-zero`.
- **Comparing with the old index.** Points depend on the position after the rotation. Let them run `descending`.

## Prerequisites

- Arrays, and ranges that include both ends.
- Remainders, for counting round from the last rotation to the first.
- Adding up values while walking from left to right.
