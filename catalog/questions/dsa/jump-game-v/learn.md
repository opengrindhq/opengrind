## Pattern

Dynamic programming over the spots, taken from the lowest height to the highest. Each spot stores the longest walk that starts on it.

## Key insight

A jump always lands on a lower spot. So if the lowest spots are worked out first, every length a spot needs is already known.

## Questions that lead there

1. Show `question`. From the blue spot, why is one side open and the other shut?
2. How would you find the longest walk with no cleverness at all? How many walks are there in a row that only falls?
3. Two walks reach the same spot by different ways. Does it change what they can do next?
4. Show `one-spot` up to the shade. Which spots can the walk go to next? Now show where it can land.
5. If you knew the longest walk from each green spot, what would the longest walk from the orange one be?
6. What do all the places a jump can land have in common?
7. So which spot could you work out first, needing nothing else? Which one next?
8. Show `lowest-first`, then step through it. Before each step, ask for the new length.
9. At the last step, the 6 already has a walk of 3. Why can't the 9 build on it?
10. What happens when two spots have the same height? Show `same-height`, then step through it.

## Traps

- **Jumping over a taller spot.** Ask: "What stands between the two?" Show the jump-over picture, then let them run `jump-over-taller`.
- **Letting equal heights through.** An equal height can't be landed on. Let them run `plateau-blocks`. It can't be passed either. Let them run `equal-in-between`.
- **Looking too far.** The scan stops after d steps, even when nothing blocks it. Let them run `d-limits-reach`.
- **Filling the lengths from left to right.** A spot then reads lengths that aren't ready. Let them run `decreasing-run`.

## Prerequisites

- Sorting indexes by the value they point to.
- Saving the answer to a smaller question and using it again.
