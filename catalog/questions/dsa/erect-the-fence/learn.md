## Pattern

Walk the outside of a set of points. Sort them, then make one pass each way, and drop a point whenever the path turns the wrong way.

## Key insight

On a walk along the bottom from left to right, a right turn puts the middle tree above the straight line between its neighbours. So that tree is not on the lower side, whatever comes later. A straight turn keeps it, because the fence touches it.

## Questions that lead there

1. Show `question`. Which trees does the tightest fence touch, and how did you see it?
2. For one tree, how could a straight line prove that it is on the fence? What must be true of the other trees?
3. How can a sum say which side of the line a tree is on? Show `every-line`, then step through it.
4. How many checks could that take for 3,000 trees?
5. Now walk along the bottom of the garden from left to right. Which way does a fence with no dents turn?
6. Show `cut-corner` up to the path. It turned right. What does the straight line between the outer two trees say about the middle one? Now show the straight line.
7. After you drop a tree, why must you test again before the new tree joins?
8. What do you do when the three trees are in a straight line?
9. Which part of the fence is still missing after the first walk? Show `two-walks`, then step through it.
10. Each tree joins once in a walk. How often can it be dropped, and what does that make the cost?

## Traps

- **Dropping a tree on a straight stretch.** Ask: "The turn is 0. Does the fence touch the middle tree?" Let them run `edge-midpoints`.
- **Treating the two sides differently.** Ask: "Does a straight stretch on the top count the same as one on the bottom?" Let them run `top-edge-only`.
- **Walking only one way.** Ask: "Which trees did the first walk drop that the fence still touches?" Let them run `diamond-center`.
- **A single tree, in the version that tests lines.** Ask what the loop over partners does when there are none. Let them run `single-tree`.
- **Listing the end trees twice.** Ask: "Which trees are on both sides?" Let them run `triangle-inside`.

## Prerequisites

- Coordinates, and which side of a line a point is on.
- Sorting by one value, then by another.
- A stack: add and remove at one end.
