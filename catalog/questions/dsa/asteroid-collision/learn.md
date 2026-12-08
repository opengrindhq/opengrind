## Pattern

Read the row once and keep the survivors so far in a stack, newest on top. Each new arrival only ever has to deal with the top of that stack, and that is where its meetings happen.

## Key insight

A left-moving asteroid meets right-moving survivors in order, nearest first, and it keeps going only while it wins. A right-mover can be destroyed only by a left-mover that arrives later. So the stack always holds the survivors so far, and its right-movers are the ones that can still meet something.

## Questions that lead there

1. Which pairs of asteroids can meet at all? Describe the directions.
2. Take two asteroids, one moving right and one moving left, side by side. Who survives?
3. What if the left-mover is bigger than the right-mover? Does it stop, or does it have more to do?
4. Which asteroid will the next left-mover meet first, and why?
5. What happens to the asteroids a left-mover has already destroyed when it moves on?
6. What is the cheapest way to find the nearest right-mover again and again?

## Traps

- **Letting a tie destroy only one asteroid.** Ask: "When two asteroids are the same size, how many are gone?" Let them run `tie-trap`.
- **Stopping after one meeting.** Ask: "Can a big asteroid meet more than one?" Let them run `cascade-trap`.

## Prerequisites

- Stacks: push, pop, and reading the top.
- Walking a list once and keeping state from one step to the next.
