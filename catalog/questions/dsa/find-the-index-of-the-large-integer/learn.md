## Pattern

Binary search by comparing sums. Split the range into two sides of the same length, and keep the side that must hold the answer.

## Key insight

All the values are equal except one. So two sides of the same length have equal sums, unless one of them holds the larger value. The side with the larger sum holds it, and the other side is ruled out. In a range of odd length the middle cell stays out of both sums, and equal sums point to it.

## Questions that lead there

1. Show `question`. Which index is the answer here? How did you find it, and could your code do the same?
2. You compare index 0 with every other index, one at a time. How many comparisons can 28 values take? How many may you make?
3. One comparison can add up many cells. Suppose two ranges of the same length have equal sums. What does that tell you about them?
4. Now one sum is larger. Where is the larger value, and which cells can you forget?
5. Show `walk`, then step through it. Before each step, ask which cells are compared and which side will be crossed out.
6. Why can no comparison in `walk` return 0?
7. The range has five cells. How would you compare two sides of the same length? What can the result be?
8. Show `middle`, then step through it. For each list, ask where the larger value is and why the other cells go.
9. When does the search stop? What would one more comparison ask for?
10. How many comparisons do 500,000 values take?

## Traps

- **Comparing one index at a time.** Ask how many comparisons 28 values can take. Let them run `long-run-ones`.
- **Putting the middle cell on one side.** Ask whether the two sides are the same length. Let them run `skip-trap`, then show the picture lopsided and step through it.
- **Treating equal sums as "go right".** Ask which cell is in neither sum. Let them run `centre-spike`.
- **Comparing once more when one cell is left.** Ask what the left side would be. Let them run `pair-small`.

## Prerequisites

- Binary search on a sorted list, moving the two ends of a range.
- Counting calls as a cost, not only how long the code runs.
