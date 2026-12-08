## Pattern

Divide and conquer on a list sorted by x: solve each half, then handle the pairs that cross the middle with a narrow check.

## Key insight

Once the best distance inside the two halves is known, a crossing pair can only win if both of its points lie within that distance of the middle line. Inside that strip, sorted by y, each point needs to be compared with only a handful of later points, because the y gap alone rules out the rest.

## Questions that lead there

1. Checking every pair works, but how many pairs is that for 100,000 points?
2. If you sort the points by x, which pairs must you compare? Are the neighbours in that order enough?
3. Split the sorted list in half. Where can the closest pair be?
4. For a pair across the split, how far from the middle line can each point be if it is to beat the best distance found so far?
5. Sort that strip by y. For one point, how many later points can still be close enough in y?
6. Why does that count stay small however many points there are?

## Traps

- **Only the neighbours in x order.** Ask: can two points far apart in x be the closest pair? Let them run `x-neighbours-trap`.
- **Ignoring pairs across the split.** Ask: where does the closest pair sit in this list? Let them run `cross-halves-trap`.
- **Repeated points.** Ask what the distance is between two copies of one point. Let them run `all-same` and `duplicate-pair-mid`.

## Prerequisites

- Sorting by a key, and merging two sorted lists.
- Recursion, and how the answers of the halves combine.
- The squared distance formula.
