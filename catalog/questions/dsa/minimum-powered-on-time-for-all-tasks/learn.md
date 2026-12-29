## Pattern

Greedy by soonest end. Serve the task that ends first, and give it the seconds that later tasks can share.

## Key insight

Every later task ends no sooner. So if its window reaches one second of the current window, it reaches every later second of it too. The latest seconds are never a worse choice.

## Questions that lead there

1. Show `question`. If second 4 is on, which tasks does it help?
2. Which seconds would you like to turn on, and why?
3. How many on and off patterns are there for 2,000 seconds? Can we try them all?
4. Look at the window that ends first. Each other window ends later. If one of them reaches second 2, does it reach seconds 3 and 4 too?
5. So which seconds should the first task take?
6. The next task finds some seconds in its window already on. What does it still have to turn on?
7. Show `fill-late`, then step through it. Before each step, ask how many seconds in the window are green.
8. Why does the last task turn on nothing?
9. Say someone has a different plan that works. Show `move-later` up to the plan. What happens if second 2 is swapped for second 3? Show the move.
10. What if each task took its earliest free seconds? Show `fill-early`, then step through it.
11. How much work does each task do when the last second is 2,000?

## Traps

- **Taking the earliest free seconds.** Ask which second a later window is more likely to reach. Let them run `earliest-trap`.
- **Sorting by start.** A long window that starts first takes seconds at its far end, and the short windows inside it can't use them. Let them run `nested-windows`.
- **Not counting what is already on.** Ask what the second of three equal tasks still needs. Let them run `identical-tasks`.
- **Counting a second twice.** Walking back, a second that is already on must be skipped, not counted as new. Let them run `example-2`.

## Prerequisites

- Sorting a list by one field.
- An array of on and off values, one for each second.
- Saying why a greedy step is safe, at least informally.
