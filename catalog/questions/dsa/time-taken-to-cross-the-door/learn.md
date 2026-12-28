## Pattern

A simulation with a queue for each direction, where the clock jumps over the time when nothing happens.

## Key insight

People going the same way always cross in number order. So only two people can be next, the front of each line, and the door's use one second ago picks between them.

## Questions that lead there

1. Show `question`. At second 0 two people are ready. Who crosses, and which rule decides it?
2. What do you need to remember about the door to decide the next second?
3. How would you find who crosses by looking at everybody? Show `every-second`, then step through it.
4. Stop at the second when nobody crosses. Which way does the door favour after it, and why?
5. How much looking is that for 100,000 people? What if one of them is ready at second 1,000,000,000?
6. Take two people going the same way. Can the one with the higher number ever cross first?
7. So how many people could possibly be next? What would you keep to find them at once?
8. Show `two-lines`, then step through it. Why did the clock go straight to second 6?
9. After that jump, how does the code know the door had been unused? Show `old-direction` and step through what happens when it doesn't.

## Traps

- **Remembering the direction but not when.** After an unused second the door favours out again. Let them run `idle-reset-trap`.
- **Serving in order of number only.** The door's last use matters more than who came first. Let them run `tie-both-ways`.
- **Always letting people out first.** Somebody going out waits while people keep going in. Let them run `zero-streak`.
- **Starting the memory at "in, one second ago".** The door is unused before second 0, so out comes first. Let them run `example-1`.
- **Moving the clock to the next arrival while people still wait.** Jump only when both lines are empty. Let them run `spaced-ends`.
- **Leaving out people who are ready this very second.** Compare with at most, not less than. Let them run `single-exit`.
- **Walking through a long gap one second at a time.** Ask how many seconds pass before anyone is ready in `value-limits`.

## Prerequisites

- A queue: join at the back, leave from the front.
- Following a clock in a loop, with variables for what happened last.
