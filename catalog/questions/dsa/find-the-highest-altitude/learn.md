## Pattern

A running total over one pass (a prefix sum), keeping the highest value it reaches.

## Key insight

Each altitude is the one before it plus one gain. So one number, carried along, gives every altitude, and a second keeps the highest. Both start at 0, because the starting point counts.

## Questions that lead there

1. Show `question`. What do the gains tell you, and what do they leave out?
2. How would you work out the altitude at point 3?
3. Now point 4. Do you have to add all the gains again?
4. Adding from the start for every point: how much work is that for `n` gains?
5. So which number do you carry from one point to the next? Show `walk`, and step to the second gain.
6. Before the next step: will the green line move? What decides that?
7. Step to the end. The hiker finishes at 0. Why isn't that the answer?
8. What should `highest` be before the first step? Show `start-left-out`, then step through it.
9. Which point did that version never compare?

## Traps

- **Returning the last altitude.** Ask: "Is the end of the walk always the highest point?" Let them run `peak-then-fall`.
- **Leaving out the start.** Ask what the highest point is when every step goes down. Let them run `all-down`.
- **Returning the largest gain.** Ask how high three climbs of 2 take the hiker. Let them run `steady-climb`.
- **Starting the highest at the first gain.** It looks fine when the first step climbs. Let them run `one-drop`.

## Prerequisites

- Arrays and a single pass over them.
- Adding positive and negative integers.
- Keeping a best-so-far value in a loop.
