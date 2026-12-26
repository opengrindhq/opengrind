## Pattern

Divide and conquer on a list sorted by x: solve each half, then measure the few pairs across the cut that can still be closer.

## Key insight

The best distance from the two halves says which points can still matter. A point that far from the cut line is at least that far from every point on the other side. The points nearer to the line are the strip. In y order, each of them meets at most seven points after it before the y gap alone is too big.

## Questions that lead there

1. Show `question`. Which two points are the closest, and how would you be sure?
2. How many pairs are there for 100,000 points? Show `every-pair`, then step through it.
3. Sort the points by x. Is it enough to measure neighbours in that order? Show `neighbours-miss`, then step through it.
4. Cut the sorted list in half. Where can the closest pair be?
5. What if we return the better of the two halves? Show `cut-missed`, then step through it.
6. The halves gave a best distance. How near the cut line must a point be to make a closer pair? Show `halves`, then step through it.
7. The strip may still hold every point. If we take its points from lowest to highest, when can one point stop? Show `strip-in-y-order`, then step through it.
8. How many points can one point meet before it stops? Show `few-in-reach`, one part at a time.
9. The halves come back in y order. What does that make the work at each level, and how many levels are there?

## Traps

- **Measuring only neighbours in x order.** Ask: "Can the closest two points have another point between them in x order?" Let them run `x-neighbours-trap`.
- **Leaving out the pairs across the cut.** Ask: "Where is the closest pair in this list, and which half measured it?" Let them run `cross-halves-trap`.
- **Joining the two halves' lists without merging them by y.** Ask: "You stopped at a big y gap. Can a later point be lower?" Let them run `example-2`.
- **Using only the left half's best.** Ask: "Which of the two answers should the check across the cut start from?" Let them run `mixed-signs`.
- **Dropping repeated points.** Ask: "How far apart are two copies of one point?" Let them run `duplicate-pair-mid`.

## Prerequisites

- Sorting by one value, and merging two sorted lists.
- Recursion, and putting the answers of two halves together.
- Squared distance: the x gap squared plus the y gap squared.
