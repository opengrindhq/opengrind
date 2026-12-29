## Pattern

One spot for many weighted points, with Manhattan distance. The two axes separate, and the best coordinate on each is the weighted median: sort by coordinate, then add up weights until they reach half.

## Key insight

The part of the cost paid along x never depends on y, so each axis is its own question. On one axis, a step forward adds the weight at or behind you and saves the weight ahead. Move on while the weight ahead is larger, and stop at the first value where it isn't.

## Questions that lead there

1. Show `question`. If you stand at x = 1, y = 0, what does each point pay?
2. How would you find the best spot with no cleverness? Which spots are worth trying, and why not the ones in between?
3. Show `every-crossing`, then step through it. What stays the same down a column of the x parts? What stays the same along a row of the y parts?
4. What does that let you do with x and y? How much work is it to try every crossing for 100,000 points?
5. Take x alone and move one step right. Which points pay more, and by how much? Which pay less?
6. So what two sums tell you whether to go on? Show `weigh` at its start, then step through it.
7. After the stop, why can the cost never get smaller again further on?
8. What must you do to the points first, so that one pass can keep both sums? Why once for each axis?
9. The spot is known, and it may be empty. How do you get the answer? Show `pay`, then step through it.

## Traps

- **Taking the middle value by count.** Ask: "Does a heavy point pull the spot towards itself?" Let them run `weight-trap`.
- **Trying only the given points.** Ask whether x and y must come from the same point. Let them run `example-4`.
- **Rounding half of the total down.** Ask when the weight at or behind really reaches half of an odd total. Let them run `monotone-steps`.
- **Skipping the sort.** The points arrive in any order. Ask what "behind" means then. Let them run `small-cloud`.
- **A 32-bit total.** Ask how large the answer gets with every point at the top weight, in two far corners. Let them run `heavy-corners`.

## Prerequisites

- Sorting pairs by their first item.
- A running sum over a list.
- Manhattan distance: the steps across plus the steps up or down.
