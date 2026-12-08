## Pattern

A window that grows at the right and shrinks at the left, keeping at most one zero inside.

## Key insight

Keep a stretch with at most one zero. Moving the right end forward adds one position. If a second zero appears, move the left end forward until one zero is left. A window that moves only forward is never restarted, so every position is passed once by each end.

## Questions that lead there

1. How many starting points would you have to try, and how much work is each one?
2. If you extend a run to the right and meet a second zero, what do you know about the stretch so far?
3. Where should the left end go when a second zero appears? Must it go back to the start?
4. What is the longest window you can have with at most one zero, and how do you record it?
5. What does the one flip let you do that a plain run of ones does not?

## Traps

- Restarting at a zero. Ask: "The ones before the first zero: are any still usable?" Let them run `edge-restart-trap`.
- Ignoring the flip. Ask: "What could one zero between two runs do?" Let them run `edge-single-zero-between`.
- Trying every start on a long run. Ask: "How many times is a long run of ones rescanned?" Let them run `large-all-ones`.

## Prerequisites

- Two indices moving through an array in one direction.
- Saying why a window that never goes back does each step once.
