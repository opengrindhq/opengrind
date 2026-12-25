## Pattern

Dynamic programming on a grid: each cell keeps a count for each direction, built from its neighbour's count. Then one rule combines the four counts.

## Key insight

A `1` adds one to the run of ones beside it, so its count is its neighbour's count plus one. A `0` counts 0. The order at a cell is the smallest of its four counts, because all four arms must be equally long.

## Questions that lead there

1. Show `question`. What must hold `1` for a plus sign of order 2? Of order 3?
2. How would you find the largest order with no cleverness at all? Show `walk-out`, then step through it.
3. Why can the walk stop at the first ring with a `0` in it?
4. Two cells next to each other both walk upwards. Which ones do they both pass?
5. If you know how many ones run up from the cell above, what is the count for this cell? What if this cell holds `0`?
6. Show `up-and-left`, then step through it. Why does it go from the top left?
7. Which neighbours do the down and right counts need, and where must that pass start? Show `down-and-right`.
8. One cell has 3 ones going down but only 1 going left. How big is its plus sign? Show `smallest-count`, then step through it.
9. Does the centre count in all four directions? What order does a lone `1` get?

## Traps

- **Leaving out a direction.** Ask: "Which arm could a mine cut short, and does your code look at all four?" Let them run `right-arm-trap`.
- **Letting a mine be the centre.** Ask: "Does the centre itself need to hold a one?" Let them run `centre-mine-trap`.
- **Counting down and right in the first pass.** The neighbour they need has no count yet, so they never grow past 1. Let them run `corner-pair`.
- **Leaving the cell out of its own count.** Then a lone one gets order 0. Let them run `ring-mines`.

## Prerequisites

- Grids as lists of rows, and walking them forwards and backwards.
- Taking the smallest of a few values, and keeping the largest seen so far.
