## Pattern

Dynamic programming over positions. Each position remembers the longest run that ends there, one answer for each step.

## Key insight

The last two numbers of a run fix its step. So a new number that follows an earlier one makes the longest run ending there, with that step, one longer. That length is already known, so nothing is walked again.

## Questions that lead there

1. Show `question`. If you had already chosen the first two numbers of a run, what would you know about the third?
2. So how would you find the longest run with no cleverness at all? Show `every-pair`, then step through it.
3. Look at the pair at positions 2 and 3. Which numbers does its walk take? Which earlier walk already passed through them?
4. How many pairs is that for 1000 numbers, and how long can each walk be?
5. Now look from the other end. A new number wants to follow an earlier one. What do you need to know about the earlier number?
6. Is one length for each position enough, or does the step matter too?
7. Two runs end at the same position with the same step. Which one should you keep, and why is it safe to forget the other?
8. Show `longest-here`, then step through it. Which box does each new number read, and which box does it fill?
9. What does an empty box mean, and how long is the run then?
10. In the last step, the box already holds 2. Why does it change to 4?

## Traps

- **Neighbours only.** Ask whether a run has to use numbers next to each other. Let them run `skip-one-between`.
- **The first step only.** Ask what happens if the first two numbers aren't both in the best run. Let them run `early-gap-trap`.
- **Keeping the first length found for a step.** Two equal numbers give a new one the same step, and the second may give more. Let them run `repeats-mixed`.
- **Losing the sign of the step.** Going up by 5 and down by 5 are different runs. Let them run `alternating-twos`.
- **Allowing only steps above zero.** Equal numbers form a run too. Let them run `all-equal-run`.
- **Counting an empty box as 0.** The earlier number is there, so it counts 1. Let them run `example-2`.

## Prerequisites

- Nested loops over pairs of positions.
- A hash map with a number as its key.
