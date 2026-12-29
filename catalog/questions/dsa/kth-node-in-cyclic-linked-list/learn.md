## Pattern

A walk that goes round a loop, shortened by taking out whole laps with a remainder.

## Key insight

A whole lap of the loop ends on the node it started from. So only the steps left over after the whole laps decide where the walk stops.

## Questions that lead there

1. Show `question`. After the last node, where does the walk go next?
2. How would you find the node with no cleverness at all? Show `walk`, then step through it.
3. Look at the bottom row of `walk`. What do you notice once the walk is in the loop?
4. How long would that take for a billion steps?
5. If you go once round the loop, where do you end up? How many steps does that take?
6. So what can you take off the walk without changing where it stops? Show `one-lap-less`, then step through it.
7. When do you stop cutting, and what does the number that is left tell you?
8. How many cuts would a billion steps on two nodes need? What single sum makes them all at once?
9. Which steps are not part of any lap? Show `lap-rows`, then step through it.
10. What if the walk is shorter than the list? Is there any lap to take out?

## Traps

- **Treating the whole list as one circle.** The laps go back to the start of the loop, not to the head. Ask where the link after the last node leads. Let them run `steps-equal-length`.
- **Wrapping all the steps.** The steps that lead to the loop are not part of any lap, so take them off first. Let them run `wrap-past-length`.
- **Wrapping a walk that ends before the loop.** Taking off the steps to the loop gives a negative number. In Python the remainder then points at the wrong node, as `steps-before-loop` shows. Some languages give a negative remainder, which is right here only by luck.
- **Taking every step.** It is correct but far too slow. Ask how many moves `example-3` makes on its two nodes.

## Prerequisites

- What a linked list is, and following its links one at a time.
- The remainder of a division, and what it means to count round in circles.
