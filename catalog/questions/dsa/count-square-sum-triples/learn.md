## Pattern

Fix two of the three numbers, then work out the third instead of searching for it.

## Key insight

Squares only grow, so a pair `a`, `b` leaves at most one `c` to check: the square root of the total, rounded down.

## Questions that lead there

1. Show `question`. How do the dots in the first two squares compare with the dots in the third?
2. If (3, 4, 5) counts, does (4, 3, 5) count too?
3. How would you count them with no cleverness at all? Show `every-triple`, then step through it.
4. For one pair, how many values of `c` can match? Why never two?
5. So how much of that top row did we need to try?
6. Given only the total, how would you find that one `c`? Show `one-c` with its first total.
7. What happens when the total isn't a square? Show the second total.
8. The third total is a square. Why doesn't it count? Show the third total.
9. Which two checks does each pair need? Show `pairs-and-root`, then step through it.
10. The green cells come in mirrored pairs. Do we need to double anything?

## Traps

- **Leaving out a c equal to n.** Ask: "The limit is 13. Does 5, 12, 13 fit?" Let them run `thirteen`.
- **Not checking the limit at all.** Ask what c is for 5 and 12, and whether it is allowed. Let them run `example-1`.
- **Trusting the rounded root.** Ask what the rounded root of 1 + 1 is, and whether it squares back. Let them run `example-2`, where nothing should count.
- **Counting each pair in one order only.** Ask how many cells of the grid 3 and 4 make. Let them run `example-1`.

## Prerequisites

- Loops inside loops.
- Squares and square roots, and rounding down.
