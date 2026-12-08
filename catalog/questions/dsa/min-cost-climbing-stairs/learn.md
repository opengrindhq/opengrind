## Pattern

Build the best answer for each step out of the best answers for the steps just below it.

## Key insight

A step can be reached only from the two steps below it. So the cheapest total to reach each step needs only the two values before it, and the top is the answer.

## Questions that lead there

1. Which steps can you arrive at from step 3?
2. Does the cheapest route to step 3 depend on how you got to step 1?
3. How many numbers do you need to remember as you go up?
4. Where can the climber begin, and what does it cost to begin there?
5. When you are on step 4, which two earlier steps decide the cheapest total?

## Traps

- **Starting only on step 0.** Ask: "Where may the climber begin?" Let them run `start-on-step-one`.
- **Moving one step at a time.** Ask: "What does a jump of two steps save?" Let them run `one-at-a-time-trap`.
- **Always taking the cheaper next step.** Ask whether the cheapest next step always leads to the cheapest route. Let them run `cheaper-now-trap`.

## Prerequisites

- Arrays and a single pass over them.
- Choosing the smaller of two options at each step.
