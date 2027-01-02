## Pattern

Counting equal steps with a division, after setting apart the one step that is different.

## Key insight

The last jump has no slide after it. So the frog only has to climb to `depth - up`, and every full cycle before that gains `up - down`.

## Questions that lead there

1. Show `question`. After one jump and one slide, how high is the frog?
2. How would you count the jumps with no cleverness at all? Show `every-jump`, then step through it.
3. In that run, which jump is different from the others, and how?
4. The well is 10^9 deep and each cycle gains 1. How many passes does the loop make?
5. Show `last-jump-zone` at the start. How much higher does each jump start than the one before it?
6. From which heights does a single jump get the frog out? Step to the shaded band.
7. How many cycles does the frog need to reach that band? What if the division isn't exact? Step on to check.
8. Why is the answer one more than the number of cycles?
9. What should happen when the first jump already reaches the top?

## Traps

- **Rounding the cycles down.** Ask: "After that many cycles, does one jump get it out?" Let them run `just-short-of-top`.
- **Dividing the whole depth by the gain.** This gives the last jump a slide it never has. Let them run `lands-on-top`.
- **Sliding before checking.** A frog that touches the top is out. Let them run `exact-first-jump`.
- **Dividing when the first jump is enough.** The gap is negative and the count comes out as 0. Let them run `one-jump-short`.

## Prerequisites

- A loop that keeps a running value.
- Whole-number division, and what it does with a remainder.
