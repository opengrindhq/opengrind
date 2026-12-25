## Pattern

Fix one point as the middle, then count the other points in a hash map by one measurement: the squared distance.

## Key insight

An outer point matters only through its distance from the middle. So points at the same distance form a group, and a group of m points gives m times (m minus 1) ordered pairs.

## Questions that lead there

1. Show `question`. Which point could be the middle of a boomerang here, and why?
2. How would you count them with no cleverness at all? Show `every-triple`, then step through it.
3. Two green lines hold the same three points. Why do they both count?
4. How many triples is that for 500 points? Which measurements does it repeat?
5. Fix one middle point. What must be true of the two outer points? Show `one-middle` at its start.
6. If we measure each point once, what do we need to remember about the points before it? Now step through it.
7. Look at the green block. How many ordered pairs does a group of three points give? What about m points?
8. The middle is in the list too. What does it add to the count?
9. Is one middle enough? Show `every-middle`, then step through it.
10. What does the whole thing cost now, in time and in space?

## Traps

- **Counting each pair once.** Ask: "If the two outer points swap places, is that a new boomerang?" Let them run `one-center-trap`.
- **Measuring the walk.** Adding the across and up steps is not the straight line. Let them run `manhattan-trap`.
- **Trying only the first point as the middle.** Ask: "Can another point be the middle?" Let them run `line-five`.

## Prerequisites

- Squared distances, and why they avoid square roots.
- Counting with a hash map.
