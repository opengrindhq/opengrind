## Pattern

Modular arithmetic: counting on something that starts again, such as a clock.

## Key insight

The clock shows the same hour every 24 hours. So add the whole delay, then take out the full days: the remainder after dividing by 24 is the hour shown.

## Questions that lead there

1. Show `question`. The train is due at 20 and is 10 hours late. What does the clock show one hour later?
2. What does it show after 23?
3. How would you find the answer with no cleverness at all? Show `one-hour`, then step through it.
4. How many steps does that take for a delay of 24 hours? Which of them did anything but add one?
5. Add the whole delay at once. What total do you get, and why can't the clock show it?
6. Show `same-place` at its start. Pick a place in the upper grid. How much larger is the number in the same place below?
7. Find 30. Which clock hour is it? Now step through the picture.
8. Which operation takes out every full day and keeps what is left?
9. What happens when the total is exactly 24? Let them answer, then show `stuck-at-midnight` and step through it.

## Traps

- **Wrapping only past 24.** The code tests `total > 24`, so midnight shows as 24. Ask: "Which hours can the clock show?" Let them run `exact-midnight`.
- **Forgetting to wrap at all.** The plain sum is right only while the train arrives the same day. Let them run `just-past-midnight`.
- **Wrapping at 12.** This clock counts 24 hours, so 12 and 0 are different hours. Let them run `just-before-midnight`.
- **Wrapping at 23.** Taking the remainder after dividing by 23, because 23 is the last hour. There are 24 hours, since 0 is one of them. Let them run `just-before-midnight`.

## Prerequisites

- Integer addition.
- The remainder operator, `%`.
