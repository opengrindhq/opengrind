## Pattern

Modular arithmetic: turn a written time into one number, then measure along something that starts again, such as a day.

## Key insight

Each time is a count of minutes since midnight. Subtract the two counts. A negative result means `second` has gone by today, so the next one is exactly 1,440 minutes later.

## Questions that lead there

1. Show `question`. You start at 10:15pm. Will you reach 2:45am before or after midnight?
2. How would you find the answer with no cleverness at all? How many steps could counting minute by minute take?
3. What makes 10:15pm awkward to subtract from? What single number could stand for it?
4. Show `to-minutes` at its start. Which box belongs to 10pm, and what does it say? Now step through it.
5. Which row and box does 12am belong to? What about 12pm? Let them answer, then show `twelves` and step through it.
6. Show `forward` and step to the second time. Is 2:45am to the left or the right of 10:15pm?
7. What does a negative difference tell you about the direction? Where is the next 2:45am?
8. Step to the end. Why can't there be a closer 2:45am ahead of us?
9. Which single operation gives the right gap whether the difference is negative or not?
10. What if someone drops the minus sign instead? Let them predict the answer for 11pm to 1am, then show `backward` and step through it.

## Traps

- **Dropping the minus sign.** The size of the difference is the trip back, not the trip forward. Ask: "Which way does time run?" Let them run `wide-gap-early`.
- **Counting 12 as 12.** Then 12am becomes 720 and 12pm becomes 1,440. Two such times can hide it, because both are wrong by the same amount. Let them run `over-midnight`.
- **Expecting a colon.** A time such as 3pm has no minutes, so splitting on the colon gives one part. Let them run `bare-hours`.
- **Adding a day to equal times.** Adding 1,440 when the difference is zero or less turns a gap of zero into 24:00. Let them run `same-noon`.
- **Forgetting to pad.** Two minutes must be written 00:02, not 0:2. Let them run `over-midnight`.

## Prerequisites

- Cutting a string into parts and reading a number from text.
- Integer division and the remainder operator, `%`.
