## Pattern

Pick two items that define the answer, then look up the rest in a set. Checking a pair costs one lookup instead of a scan.

## Key insight

A rectangle with sides parallel to the axes is set by two opposite corners. Those two fix the other two corners, so each pair of points needs only two lookups, not a search through every group of four.

## Questions that lead there

1. How many groups of four points are there with 500 points?
2. Which two corners of a rectangle are enough to know where the rest must be?
3. Can two corners that share an x value be opposite corners?
4. Once you have the other two corner positions, how do you check that they are there?
5. What is the area, given the two opposite corners?

## Traps

- **Checking only one missing corner.** Ask what happens when the other corner is missing. Let them run `corner-trap`.
- **Returning a large starting value.** Ask what the answer should be when there is no rectangle. Let them run `no-answer-trap`.
- **Pairs that line up.** Ask whether two points with the same x can be opposite corners. Let them run `shared-lines`.

## Prerequisites

- Sets: checking whether a point is present.
- Area of an axis-parallel rectangle.
- Counting pairs of points.
