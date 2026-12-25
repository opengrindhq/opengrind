## Pattern

Take every pair of points, one from each set, work out the offset between them, and count how often each offset comes up.

## Key insight

One black cell from each picture fits exactly one slide. So the overlap of a slide is the number of pairs that need it, and one pass over the pairs gives every overlap.

## Questions that lead there

1. Show `question`. Can you find a slide that makes some black cells meet? How many meet?
2. How would you find the best slide with no cleverness? Show `every-slide`, then step through it.
3. In that picture, which way does the best slide go? What would a loop that starts at 0 do? Show `only-down-right`.
4. How many slides are there for a grid of 30 by 30, and how many cells does each one check?
5. If a picture has only five black cells, which of those checks can ever add to an overlap?
6. Pick one black cell in each picture. Which slide puts the first on top of the second? Is there another?
7. Show `agreeing-pairs` up to the first pair, then ask for the slide of the next two. What do three pairs with the same slide tell you?
8. So what would you count, and what would you look for at the end? Show `tally`, then step through it.
9. Could two pairs with the same slide be the same overlapping cell? Why not?
10. How much work is that with `a` and `b` black cells? What if both pictures are fully black?

## Traps

- **Down and right only.** Ask: "Can the best slide move the picture up or to the left?" Let them run `up-left-trap`.
- **Lining up the first black cells.** Ask: "Why should the first black cell of each picture be partners?" Let them run `first-ones-trap`.
- **Dropping the sign of the difference.** Ask: "Is one step up the same slide as one step down?" Let them run `full-pictures`.
- **Packing the slide into one number with no room.** Row steps times n, plus column steps, can give two slides the same number. Let them run `random-five`.
- **Starting the best count at 1.** Ask what happens when a picture has no black cells. Let them run `example-3`.

## Prerequisites

- Grids, and naming a cell by its row and column.
- Counting with a map or dictionary.
