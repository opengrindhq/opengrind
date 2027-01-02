## Pattern

Keep what you need about each group at its two ends, and update only what one step changes.

## Key insight

A new cell can only touch a group at one of its ends. So a size stored at both ends is enough to merge in constant time, and a count of the groups of size `m` says whether this step leaves one.

## Questions that lead there

1. Show `question`. After step 3, which cells are filled, and what are the group sizes?
2. How would you answer with no cleverness at all? Show `whole-row`, then step through it.
3. How many cells does that read for 100,000 steps?
4. Compare two lines of the grid next to each other. Which groups can one new cell change?
5. If you knew the sizes on its left and right, what would the new group's size be?
6. Where could you keep a group's size so that the new cell finds it right beside it?
7. After a merge, which cells must hold the new size? What about the cells in between? Show `group-ends`, then step through it.
8. You know the two old sizes and the new one. How do you keep track of how many groups have exactly `m` cells?
9. At the last step of `group-ends`, how many groups of 2 disappear?

## Traps

- **Never taking absorbed groups off the count.** Ask: "Is that group still there after the merge?" Let them run `merge-retires-run`.
- **Taking off one group when both sides have size m.** Ask what the new cell had on each side. Let them run `example-2`.
- **Writing the new size only at the new cell.** Ask which cell the next step will look at. Let them run `shuffled-six`.
- **Accepting m filled cells inside a longer group.** Ask if a group of 3 is a group of 2. Let them run `example-3`.
- **Missing the group that reaches the end of the row,** when scanning. Let them run `full-run-at-end`.

## Prerequisites

- Arrays and a single pass over them.
- Keeping a count up to date as things are added and removed.
