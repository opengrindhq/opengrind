## Pattern

Breadth-first search from many starting cells at once: every land cell starts at distance 0, and each water cell keeps the first distance it gets.

## Key insight

If all the land spreads together, one step at a time, the first to reach a water cell is its nearest land. The last cell reached is the farthest from land.

## Questions that lead there

1. Show `question`. How many rows and columns away is the green cell from land?
2. With two land cells, which one decides a water cell's distance?
3. How would you find every distance with no cleverness at all? Show `every-land`, then step through it.
4. How many pairs is that on a 100 by 100 grid that is half land?
5. Could a water cell look only along its own row and column? Show `only-straight`, then step through it.
6. What if we start from the land instead? Which cells are exactly one step from some land?
7. Knowing all the cells at distance 1, how do you find the cells at distance 2?
8. Two land cells spread toward the same water cell. Whose number should it keep, and why?
9. Which order must the cells be handled in for that to work? Show `spread`, then step through it.
10. Which cell is reached last, and what does that tell you?
11. What should happen when nothing can spread, or there is nothing to reach?

## Traps

- **Looking only along the row and the column.** Ask where the nearest land to the far corner is. Let them run `diagonal-gap`.
- **Spreading only down and right.** Ask what happens when the land is in the last corner. Let them run `land-bottom-right`.
- **Starting from one land cell.** Ask which land the far corner is measured from. Let them run `two-corner-lands`.
- **Forgetting that there may be no answer.** Ask what the code returns when there is no land, and when there is no water. Let them run `lone-water-cell` and `all-land-grid`.

## Prerequisites

- A grid as cells with up to four neighbours.
- A queue: first in, first out.
