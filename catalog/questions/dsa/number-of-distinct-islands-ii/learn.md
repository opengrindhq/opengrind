## Pattern

Find every island with a flood fill, then compare the shapes while ignoring where they sit and how they are turned or flipped.

## Key insight

Give every island a name that does not depend on its place or its orientation. Take the smallest name over all eight turned and flipped copies. Two islands are the same shape exactly when their names match.

## Questions that lead there

1. How would you list all the cells of one island?
2. If two islands have the same cells but sit in different places, are they the same shape?
3. Look at the two dominoes in `turned-pair`. What changes when you turn one of them?
4. How many ways are there to turn and flip a square? Which of them should count as the same shape?
5. Could you pick one copy of the shape to stand for all of its copies? What has to be true about the copy you pick?
6. Once every island has a name, what does the number of different names tell you?

## Traps

- **Turning without flipping.** Ask whether an L can become a J by turning alone. Let them run `mirror-pair`.
- **Comparing the cells as they sit.** Ask what a quarter turn does to the cells. Let them run `turned-pair`.
- **Counting an island twice.** Ask what happens when the search reaches a cell it has already visited. Let them run `checkerboard`.

## Prerequisites

- Depth-first or breadth-first search on a grid.
- Sets and sorting of tuples.
- The basic idea of a turn and a mirror image.
