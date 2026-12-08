## Pattern

Find the outside of a set of points. Sort the points, then walk them once from each end and keep only the points that still bend the right way.

## Key insight

A point is on the fence when a straight line can pass through it with every other point on one side. Sorting by x makes the outside easy to walk: each new point either bends the outline one way, which removes the last point, or it does not.

## Questions that lead there

1. How would you decide, for one tree, whether it is on the fence? What does the line through it need to do?
2. How many lines does a test of every tree take? What happens when there are 3,000 trees?
3. Sort the trees by x. Which tree is certainly on the fence?
4. Walking from left to right, when is the last tree in your chain no longer needed?
5. What does a clockwise turn look like, and what does a straight turn look like?
6. Why do you need to walk the trees twice, and what do the two walks together cover?

## Traps

- **Dropping trees on a straight side.** Ask: "Is a tree on a straight stretch of the fence still on the fence?" Let them run `edge-midpoints`.
- **Treating the top and bottom sides differently.** Ask: "Does your rule for a straight stretch work the same on the top side as on the bottom?" Let them run `top-edge-only`.
- **A single tree.** Ask what the loop over partners does when there are no partners. Let them run `single-tree`.

## Prerequisites

- Coordinates, and the cross product of two vectors as a turn direction.
- Sorting points, and a stack used to keep the last few items of a walk.
