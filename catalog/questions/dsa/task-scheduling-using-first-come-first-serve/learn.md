## Pattern

Sort by arrival, then simulate in one pass, carrying the time the processor is free.

## Key insight

A task begins at the later of two times: when it arrives, and when the task before it ends. In arrival order, that second time is the only number to remember.

## Questions that lead there

1. Show `question`. Which task runs first, and which runs last? Does the input order tell you?
2. Two tasks arrive at time 0. Which of them goes first?
3. How would you find each next task with no cleverness at all? Show `rescan`, then step through it.
4. How many reads is that for 100,000 tasks? What are we asking again and again?
5. How could we answer that question once, for all the tasks? Show `line-up`, then step it.
6. After reordering, how do we still know where each finish time goes in the answer?
7. Take the next task in line. What two things must be true before it can begin?
8. So what do we need to remember about all the tasks before it? Show `timetable`, then step through it. Before each step, ask for the begin and finish times.
9. What happens if the processor is free and nobody has arrived? Show `no-idle` and ask what went wrong.

## Traps

- **Adding up durations only.** Ask: "What does the processor do before a late task arrives?" Let them run `idle-gap`.
- **Running tasks in input order.** Ask who arrived first. Let them run `falling-starts`.
- **Forgetting the wait.** Arrival plus duration is right only when the processor is free. Let them run `long-first`.
- **Returning finish times in running order.** The answer goes back to each task's own place. Let them run `example-2`.
- **Putting the later task first on a tie.** The one listed first runs first. Let them run `example-3`.

## Prerequisites

- Sorting positions by a value they point to.
- A loop that carries one number from item to item.
