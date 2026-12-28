## Pattern

Work on rectangles through a few prepared grids: 2D prefix sums to read a rectangle's sum, and a 2D difference array to add to a whole rectangle.

## Key insight

Each smooth patch adds one level to a whole square. Four marks at the corners say that, whatever the size of the square. One sweep at the end adds up the marks into a total and a count for every pixel.

## Questions that lead there

1. Show `question`. The blue square is one patch. Which pairs do you compare to know if it is smooth, and how many are there?
2. How could the pixels learn the levels of all the patches over them? What two numbers does a pixel need? Show `every-patch`, then step through it.
3. The pixel in row 1, column 1 is in three smooth patches. Work out its result by hand. Where do you round down?
4. Two patches side by side share pairs. How could you compare each pair only once? Show `pair-groups`, then step through it.
5. How would you get a patch's total without adding nine numbers? Show `patch-total`. In its last step, why is the pink 6 added back?
6. Suppose a mark counts for its own cell and for everything below it, right of it, or both. Where would you put marks so that only the patch gets the level? Show `corner-marks` one step at a time, and ask for the next mark before each step.
7. After three patches have left their marks, how do you get the total of one pixel? Show `sweep`, and let them work out row 1, column 1 first.
8. What does a pixel with a count of 0 get? Show `average`.
9. Which parts would cost more if a patch were 100 pixels wide?

## Traps

- **Rounding only at the end.** Ask what the level of a patch is before any averaging. Let them run `two-patches-round`: the shared pixels show 10 where they should show 9.
- **Treating a gap equal to the threshold as too large.** Ask what "at most" allows. Let them run `gap-equals-threshold`: no patch counts as smooth, so every pixel keeps its own intensity.
- **Dividing by a count of 0.** Ask what covers the pixels when no patch is smooth. Let them run `example-2`.
- **Putting the minus marks on the last row and column of the patch.** Those pixels are still covered, so the marks belong one past them. Let them run `example-1`.
- **Leaving out the fourth mark.** Ask how many minus marks count for the cell past both edges. Let them run `example-4`: only the bottom-right pixel is hurt.
- **No spare row and column.** Ask where the marks go when a patch ends at the edge of the picture. Let them run `single-zero-patch`.

## Prerequisites

- Grids stored as a list of rows, with rows and columns numbered from 0.
- Adding up a list from left to right while keeping the total so far.
- Division that rounds down.
