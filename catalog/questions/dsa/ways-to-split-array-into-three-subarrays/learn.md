## Pattern

Running totals that never go down, and two binary searches for the ends of a run of good answers.

## Key insight

Fix the first cut. As the second cut moves right, the middle piece never shrinks and the right piece never grows. So the good second cuts sit side by side, and their two ends are enough to count them.

## Questions that lead there

1. Show `question`. Which two rules must a split pass?
2. How would you count the good splits with no cleverness at all?
3. How do you get any piece's sum without adding it up again? Show `every-split`, then step through its first row.
4. In that row, what happened to the middle piece as the second cut moved right? What happened to the right piece?
5. Can a good second cut come after one that was too heavy? Why not? Step through the rest.
6. How many pairs is that for 100,000 numbers? Which cells of a row do you really need to find?
7. The left piece sums to 2. What is the smallest running total the second cut can have? What is the largest?
8. How do you find those two ends quickly? Show `two-ends`, then step through it.
9. What does it mean when `low` comes after `high`?
10. What if every number is 0? Show `all-zeros`, then step through it.

## Traps

- **Strict comparisons.** Ask whether equal sums are allowed by the rules. Let them run `tie-pieces`.
- **Only one rule checked.** Ask what the right piece has to do. Let them run `heavy-middle`.
- **Counting one split per first cut.** Ask whether one first cut can have several good second cuts. Let them run `zeros-four`.
- **An empty middle or right piece.** Ask where the second cut may stand when the left piece sums to 0. Let them run `min-zero`.
- **Adding a run whose ends have crossed.** Ask what high minus low plus one gives when high is well before low. Let them run `no-way`.

## Prerequisites

- Running totals over a list.
- Binary search for the first value that is at least a target, and the last that is at most one.
