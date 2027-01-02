## Pattern

Cross products: write a line as a start point plus steps in one direction, then measure how far each step gets us.

## Key insight

Each step along AB closes the same share of the way to line PQ. So measure how far off we start, measure what one step closes, and divide. If a step closes nothing, the lines are parallel.

## Questions that lead there

1. Show `question`. Must the meeting point lie between the given points?
2. Stand at A and look straight up at the other line. What happens to that gap with each step along AB? Show `closing-gap`, then step through it.
3. How do the gap and the amount it closes give the meeting point?
4. What goes wrong with this when PQ goes straight up?
5. We want a distance that works in any direction. Show `shrinking-triangle` at its first stage. If PQ stays put, what does the area tell you?
6. Take one step from A to B, then another. How much does each step take off? Show the next stages.
7. How do you get twice the area from two arrows? Show `count-the-steps`, then step through it.
8. The number of steps came out larger than 1. Is that a problem?
9. What does one step close when the lines never meet? Show `no-closing`, then step through it.

## Traps

- **Treating the lines as segments.** Ask: "Does line AB stop at B?" Let them run `segment-trap`, then `beyond-q-trap` for the other line.
- **Using slopes with no case for a line going straight up.** Ask what the slope is when the width is 0. Let them run `vertical-meet`.
- **Dividing before the parallel check.** Let them run `parallel-horizontal`.
- **Dropping the fraction.** In C++ and Java, dividing two integers loses it. Let them run `example-1`.
- **Calling lines parallel because their slopes are close.** With slopes counted as equal within 0.001, `near-meet` fails. Compare the integer products with 0 instead.

## Prerequisites

- Points on a plane, and the step from one point to another as across and up.
- The area of a triangle as half of base times height.
