## Pattern

Bucket sort: when the sort key is a small whole number, use it as a position instead of comparing items.

## Key insight

No distance is above rows + cols - 2. So give each distance its own list, drop each cell into the list its distance names, and read the lists from 0 up.

## Questions that lead there

1. Show `question`. How many steps is the top left corner from the center, and how did you count them?
2. How would you work out the distance of any cell without walking?
3. What is the simplest way to put the cells in order once each has a distance? Show `sort-list`, then step through it.
4. What does the sort spend its time on?
5. Which two cells of a grid are the farthest apart? So how large can a distance get?
6. If you hold a cell at distance 2, what do you already know about where it goes?
7. Show `fill`, then step through it. The center comes late in row order. Why is that no problem?
8. How do you get the answer out of the full lists? Show `read`, then step through it.
9. What does it mean when one of the lists is empty?

## Traps

- **Taking the larger gap instead of the sum.** Ask how many steps it takes to walk to a corner cell. Let them run `small-square` or `trap-diagonal`, then show the larger-gap picture.
- **Forgetting the absolute value.** Ask what the row gap of a cell above the center comes out as. Let them run `trap-diagonal`.
- **Making too few lists.** One for each row or column isn't enough. Ask how far the opposite corner is when the center is a corner. Let them run `trap-corner-2x3`.
- **Counting to the largest distance but leaving it out.** The distances run from 0 to rows + cols - 2, so there are rows + cols - 1 of them. Let them run `single-cell`, where one list is still needed.

## Prerequisites

- Walking a grid with two nested loops.
- Absolute values.
- A list of lists.
