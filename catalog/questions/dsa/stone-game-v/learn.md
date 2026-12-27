## Pattern

Interval dynamic programming, solved from short runs to long ones, with running maxima in place of a scan over every cut.

## Key insight

What Alice gains by keeping a part depends only on that part. The left parts she may keep share a first stone, and the right parts share a last stone. So the largest gain so far, kept for each first stone and each last stone, answers for a whole group of cuts at once.

## Questions that lead there

1. Show `question`. What does Alice score in this round, and which row does she play with next?
2. Which stones can be left after a few rounds? Can there be a gap between them?
3. How would you find the best cut with no cleverness at all? Show `every-cut`, then step through it.
4. The first cut there is a tie. Why does it matter which part she keeps?
5. How many runs does a row of 500 stones have, and how many cuts in all?
6. Would the most even cut always do? Show `even-cut`, then step through it.
7. As the cut moves to the right, what happens to the two totals? So which cuts keep the left part?
8. If Alice keeps a part, what does she gain in all? Does it matter which row it was cut from?
9. Where do all the left parts of one run stand in the grid? And the right parts? Show `two-groups`, then step through it.
10. The coloured cells are scanned again for every longer run. What could you keep instead? Show `running-tops`, then step through it.
11. How do you find the stone where the two groups meet without trying them all?

## Traps

- **Cutting where the totals are closest.** Ask what the kept part can still score later. Let them run `balanced-cut-trap`.
- **Looking only at the last left part and the first right part.** Those are the largest totals, not always the largest gains. Let them run `example-4`.
- **Always keeping the left part on a tie.** Ask what each side can still score. Let them run `example-1`.
- **Looking past the half.** The largest gain in the whole row of the grid may belong to a part Bob would throw away. Ask which cells are allowed. Let them run `balanced-cut-trap`.
- **Adding up the stones again for every cut.** The answer is right but the work grows. Ask how one subtraction could give the total of a part.

## Prerequisites

- Prefix sums, for the total of any run.
- Recursion that keeps the answers it has worked out.
- Binary search on totals that only grow.
