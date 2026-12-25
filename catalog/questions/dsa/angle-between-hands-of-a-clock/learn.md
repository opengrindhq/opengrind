## Pattern

Turn a moving picture into numbers: place each thing with its steady speed, then compare the angles on a circle.

## Key insight

Each hand turns at a steady speed, so its angle from the 12 is one short sum. The gap is one way round the circle. The other way round is 360 minus the gap, and the answer is the smaller of the two.

## Questions that lead there

1. Show `question`. Where exactly is the hour hand, and why is it not on the 4?
2. The rim has 60 ticks. Which tick is the minute hand on at half past six? Show `ticks` at its first step.
3. How many ticks does the hour hand cross in an hour? So how many in 30 minutes? Step on through `ticks`.
4. How do you turn a number of ticks into degrees? Step to the end of `ticks`.
5. Could you skip the ticks and place each hand in degrees? How far does each one turn in a minute?
6. Show `angles`, then step through it. Which steps does the hour hand need, and why two?
7. What does taking one angle from the other give you?
8. Try 1:50. What is the gap, and can it be the answer? Show `other-way`, then step through it.
9. Why can the smaller of the two ways never be above 180?
10. What happens at 12:00, at 6:00, at 9:00 and at 12:59? Let them say each answer first, then step through `edges`.
11. What would change if you left out `hour % 12`?

## Traps

- **Leaving the hour hand on its number.** Ask where the hour hand is at half past six on a real clock. Let them run `half-past-six`.
- **Returning the gap as it is.** Ask whether the result fits the range in the statement. Let them run `reflex-angle-trap`.
- **Losing the half tick.** In C++ and Java, `minutes / 12` on integers drops the fraction. Let them run `quarter-past-one`.
- **Reading 12 as 360 degrees.** Not a bug: without `hour % 12` the answer is still right. Ask why it still works, and which angle the face shows at 12:00.

## Prerequisites

- A full turn is 360 degrees.
- The `%` operator, and division that keeps the fraction.
