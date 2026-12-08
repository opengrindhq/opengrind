## Pattern

Put the values in order first, then the answer is found among neighbours.

## Key insight

After sorting, any value that lies between two others would leave a smaller gap on each side. So the closest pair is always two neighbours, and only the gaps between neighbours need checking.

## Questions that lead there

1. How many pairs are there in a list of 100,000 values?
2. If a third value sat between two values, what would happen to the gaps?
3. Which pairs are candidates for the closest pair once the values are in order?
4. Can more than one pair tie for the smallest gap? What does the statement ask for then?

## Traps

- **Comparing the given neighbours.** Ask whether the values next to each other in the input are next to each other in size. Let them run `unsorted-neighbours-trap`.
- **Returning only one pair.** Ask how many pairs share the smallest gap in an evenly spaced list. Let them run `one-pair-trap`.

## Prerequisites

- Sorting a list, and what sorting does to neighbours.
- Walking a sorted list once and comparing each value with the next.
