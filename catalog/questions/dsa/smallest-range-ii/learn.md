## Pattern

Greedy after sorting: pick one cut, raise every number before it and lower every number after it.

## Key insight

If a smaller number goes down while a larger one goes up, swapping their two directions never makes the spread worse. So in sorted order, one cut is enough. At each cut, only the four end numbers of the two groups can be the lowest or highest result.

## Questions that lead there

1. Show `question`. How many different sets of choices are there for four numbers? For 10,000?
2. Show `swap-directions` up to the first pair. Where do 7 and 12 land when they move apart?
3. Swap the two directions. Can either number land outside the old band? Now show the second pair.
4. Keep swapping like that. Which numbers end up going up, and which going down?
5. So with the numbers in order, how many cuts are there to try? What is the spread with no cut?
6. Show `every-cut`, then step through it. What work do we repeat at every cut?
7. Within the raised group, which number lands lowest and which lands highest? What about the lowered group?
8. Show `four-ends`, then step through it. Which two ends never change?
9. What does each cut cost now, and which part of the whole solution takes longest?

## Traps

- **Only the first lowered number can be lowest.** Ask: "Could the smallest number, moved up, still be the lowest?" Let them run `lowest-raised-trap`.
- **Only the largest number, lowered, can be highest.** Ask where the last raised number lands. Let them run `narrow-spread-trap`.
- **Subtracting 2k from the spread.** Ask what happens to a number in the middle, which must move too. Let them run `narrow-spread-trap`.
- **Forgetting no cut.** Ask what the spread is when every number moves the same way. Let them run `no-cut-best`.

## Prerequisites

- Sorting a list and reading it by position.
- Taking the smaller or larger of two candidates.
