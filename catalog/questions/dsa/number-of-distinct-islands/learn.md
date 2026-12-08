## Pattern

Walk each island once, and compare the islands by their shape rather than their position.

## Key insight

Moving an island does not change how its cells sit relative to each other. Describe each island by offsets from one of its own cells, sort them, and equal shapes give equal keys.

## Questions that lead there

1. How would you find each island once, without counting any cell twice?
2. If an island slides one square to the right, what changes in its cell positions? What stays the same?
3. Pick one cell of an island as a reference. What does each other cell look like relative to it?
4. Why must the offsets be sorted before they are compared?
5. How could a set help you count the shapes?

## Traps

- **Comparing absolute positions.** Ask what happens to two copies of one shape in different places. Let them run `same-shape-twice`.
- **Comparing island sizes.** Ask whether two islands of four cells must match. Let them run `rotated-shapes`.
- **Counting islands instead of shapes.** Ask whether three separate islands must be three shapes. Let them run `single-shape-many-islands`.

## Prerequisites

- Grid neighbours, bounds checks and a stack or queue for a flood fill.
- Sets of tuples, and sorting pairs.
