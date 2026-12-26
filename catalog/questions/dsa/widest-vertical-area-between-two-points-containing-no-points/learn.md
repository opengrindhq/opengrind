## Pattern

Drop the coordinate that doesn't matter, sort the other one, and compare neighbours.

## Key insight

A strip has no top or bottom, so only x decides whether a point is inside. A strip that skips over an x-coordinate has that point inside. So the sides of an empty strip are neighbours in sorted order.

## Questions that lead there

1. Show `question`. Which two points would you pick as the sides, and is anything between them?
2. How would you find the widest empty strip with no cleverness at all? Show `every-strip`, then step through it.
3. How much work is that for 100,000 points?
4. The point at (4, 7) is far above the others. Is it inside the strip from x = 2 to x = 10? What if it were a thousand times higher?
5. So what can we forget about each point? Show the line in `only-x`.
6. What goes wrong with a strip that skips over a dot? Now show the strip from 2 to 10.
7. So which strips can be empty? Show the last stage of `only-x`.
8. The points come in any order. How do you get each dot next to its neighbour? Show `neighbour-gaps`, then step through it.
9. Two points share x = 10. What does that do to the gaps?

## Traps

- **Comparing points in the order given.** The next point in the list may not be the next one on the line. Let them run `unsorted-points`.
- **Checking only the two ends.** The widest gap may be in the middle. Let them run `interior-widest-unsorted`.
- **Keeping the latest gap, not the largest.** Points that share an x give a gap of 0, which must not replace the best. Let them run `duplicate-x-pairs`.
- **Counting a point on a side as inside.** When trying every pair, a second point with the same x then spoils a good strip. The test is again `duplicate-x-pairs`.

## Prerequisites

- Sorting a list of numbers, and what it costs.
- One pass that keeps the largest value seen.
