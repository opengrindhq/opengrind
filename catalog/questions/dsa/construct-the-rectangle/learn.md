## Pattern

Find the two factors of a number that are closest together, by trying the widest possible width first and moving down.

## Key insight

The width is the smaller side, so it is at most the square root of the area, rounded down: the root. A wider width has a shorter length. So the first width that divides the area, going down from the root, has the smallest gap.

## Questions that lead there

1. Show `question`. Both rectangles hold 12 squares. Which has the smaller gap, and is there a third with a smaller one still?
2. How would you find the answer with no cleverness at all? Which widths would you try for 12?
3. Show `every-width`, then step through it. What happens to the bracket each time a pair is kept?
4. Why are 4, 6 and 12 no use as widths, though they divide 12?
5. How many tries is that when the area is 10 million?
6. Show `pairs`, the first stage only. As the width grows, what must its length do?
7. For 60, how wide can the width be before it is longer than its length? Show the second stage.
8. Which allowed width has the smallest gap? Show the last stage. So which width should we try first?
9. Show `widest-first`, then step through it. When it stops at 25, why is no narrower width worth a try?
10. Which areas make the search go all the way down to 1?

## Traps

- **Trying only two widths.** Ask how far below the root the first width that divides the area might be. Let them run `round-thousand`: 31 and 30 both leave a remainder.
- **Rounding the root up.** Ask whether the length is still at least the width. Let them run `pronic-fifty-six`, which comes out as `[7, 8]`.
- **Rounding the length up.** Ask whether the length and width multiply back to the area. Let them run `prime-forty-one`, where 7 × 6 is 42.

## Prerequisites

- Whole-number division and remainders.
- What a square root is.
