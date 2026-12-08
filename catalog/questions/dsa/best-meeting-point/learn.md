## Pattern

A total of distances that splits into two independent parts, one per direction, and a middle value for each part.

## Key insight

Walking distance in a grid is the row part plus the column part, so each part can be minimised alone. For a list of positions, the middle one gives the smallest total distance. Pick the middle row and the middle column, and the answer follows.

## Questions that lead there

1. Write the brute force out loud. How many cells, and how many friends, does a full 200 by 200 grid have?
2. What does the distance between two cells add up to, in rows and columns?
3. If all the friends were in one row, where would you meet?
4. Does the best row depend on the column you meet in?
5. For a list of numbers, which value gives the smallest total distance, and how would you find it?

## Traps

- **Averaging the positions.** Ask what a single far friend does to the average. Let them run `skewed-row`.

## Prerequisites

- Grids as lists of lists, and scanning them by row and by column.
- Sorting or scanning in order, and finding the middle of a list.
