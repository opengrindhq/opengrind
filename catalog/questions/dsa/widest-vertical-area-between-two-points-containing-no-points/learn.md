## Pattern

Sorting and linear scan on a single projection.

## Key insight

The vertical position of a point has no effect on whether it lies inside a vertical strip of infinite height. Therefore, the problem reduces to finding the maximum difference between adjacent values in the sorted list of horizontal coordinates.

## Questions that lead there

1. Does the vertical coordinate matter when determining if a point lies between two vertical lines?
2. If only horizontal coordinates matter, which pairs of coordinates can have an empty area between them?
3. Which pairs of x-coordinates have no points in between?
4. How can ordering the x-coordinates help you identify adjacent boundaries quickly?

## Traps

- **Scanning points without sorting.** Assuming the input is already in coordinate order fails on `unsorted-points`.
- **Checking only boundary gaps.** The widest empty region can be between interior points rather than at the extremes, as seen in `interior-widest-unsorted`.
- **Duplicate horizontal coordinates.** Points can share the same horizontal coordinate, producing adjacent differences of zero, which should not overwrite a larger gap. Tested by `same-x-all`.

## Prerequisites

- Extracting an element from a nested list.
- Sorting an array of numbers.
- Finding the maximum difference between adjacent elements.
