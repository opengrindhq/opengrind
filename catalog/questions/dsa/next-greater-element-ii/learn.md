## Pattern

Read the ring as the list written twice. Keep the positions still waiting on a stack, and let each value answer the ones it is larger than.

## Key insight

A position still waiting has met no larger value yet. So the waiting values never rise from oldest to newest, and the newest is the smallest. A value checks the newest first and stops at the first one that isn't smaller. A second walk of the list lets the values at the start answer positions near the end.

## Questions that lead there

1. Show `question`. What is the answer for position 3? Where did you have to look?
2. How would you draw the ring as a line, so that a search never has to jump back? Show `scan-each`, up to its start.
3. How many places ahead can one search ever need to go?
4. Step through `scan-each`. Which two positions walk to the same 50?
5. If all values are equal, how many looks is that for 10,000 values?
6. Turn it round. When a value is read, which earlier positions can it answer?
7. Positions 0, 1 and 2 are all still waiting. Could position 1 hold more than position 0? Why not?
8. So which waiting position should a value check first, and when can it stop? Show `waiting-stack`, and step to the end of the first walk.
9. Which positions are still waiting now? What could still answer them? Step on through the second walk.
10. Why does the second walk add nobody to the stack?
11. How many times can one position go on the stack, and come off? Show `skipped-looks`, and ask why each cross is safe.
12. Who is on the stack at the very end, and why is -1 right for them?

## Traps

- **Walking the list only once.** Ask: "What can the last value find on a ring?" Let them run `wrap-trap`.
- **Counting an equal value as larger.** Ask whether a value is strictly larger than an equal copy of itself. Let them run `equal-trap`.
- **Adding positions again on the second walk.** The answers still come out right, but the stack holds positions twice. Ask what a second entry could learn that the first did not.
- **Calling it quadratic.** There is a loop inside a loop. Ask how many positions can come off the stack in the whole run.

## Prerequisites

- Using a stack: push, pop and look at the top.
- The remainder operator `%`, to turn a place on the doubled line back into a position.
