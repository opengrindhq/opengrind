## Pattern

Work out the square from one known corner. Store how many copies of each point there are, then look up the three other corners.

## Key insight

The query point is one corner. A square is set by the corner opposite it, so only the stored points that can be that corner need checking. For each such point, the other two corners are fixed, and their copies can be multiplied together.

## Questions that lead there

1. If you know one corner and the side length, where are the other three corners?
2. Which stored point could sit directly across from the query?
3. What must be true of its x and its y compared with the query's, for it to be a corner of a square with positive area?
4. Once the opposite corner is chosen, how many of the other corners are fixed?
5. A point is added twice. Does it give one square or two? What should the count store?
6. How many candidate corners do you have to look at, and how many does a scan of all stored points cost?

## Traps

- **Treating a repeated point as one point.** Each copy is a separate point, so the copies multiply. Let them run `duplicates-corners`.
- **Counting a square with no area.** A stored point equal to the query passes a naive test. Let them run `trap-query-on-point`.

## Prerequisites

- Counting items with a hash map.
- Using the coordinates of one point to find the others of a shape.
