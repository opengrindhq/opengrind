## Pattern

Flood fill on a grid, with a label for each region. Measure every region once, then combine the regions around each empty cell.

## Key insight

Flipping a zero joins the whole islands on its four sides and changes nothing else. So count each island once, then add up the different islands around each zero, plus one for the flipped cell.

## Questions that lead there

1. Show `question`. If you flip the centre zero, which islands become one?
2. How would you find the best zero with no cleverness at all? Show `flip-each`, then step through it.
3. Which island was walked more than once? Did its own size ever change?
4. How could you count each island only once, and find its size again from any of its cells? Show `label-once`, then step through it.
5. Why does a 1 with no label always start a new island?
6. With labels and sizes ready, what does one zero have to read? Show `combine`, then step through it.
7. Can two sides of a zero have the same label? What should happen then? Show `once-per-side`, then step through it.
8. What should the answer be when the grid has no zeros? What about no ones?

## Traps

- **Counting one island twice.** Ask: "If one island touches the zero on two sides, how often should its size count?" Let them run `corner-touched-twice`.
- **Looking one way only.** Ask: "Which neighbours of a zero did you check?" Let them run `forward-only`.
- **Adding one to the biggest island.** Ask: "What does flipping a zero between two islands do to both?" Let them run `bridge-two`.
- **Forgetting the grid with no zeros.** Ask what the second pass does when there is nothing to flip. Let them run `all-ones-3`.

## Prerequisites

- Flood fill over a grid, from one cell to all cells it connects to.
- Using a set to keep each item once.
