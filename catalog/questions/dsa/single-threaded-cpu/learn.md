## Pattern

A clock that moves from event to event, with a min-heap holding the tasks that are waiting.

## Key insight

The clock only moves forward, so each task joins the waiting pool once and leaves it once. Sorting by release time says who joins next. A min-heap of (duration, number) pairs says who leaves next.

## Questions that lead there

1. Show `question`. At time 1, which task can start? When does it end, and who is waiting by then?
2. With no cleverness, how would you find the next task? Show `rescan`, then step through it.
3. Which tasks does it read again at every step? How many reads is that for 100,000 tasks?
4. Can a released task ever become unreleased? So in what order do tasks join the waiting ones?
5. If the tasks are lined up by release time, when can you stop looking for new ones?
6. The pool gains tasks and loses its shortest. What keeps the smallest item in front while that happens?
7. Show `timetable`, then step through it. At the tie, what pair could we store so that the lower number comes out first?
8. A short task is released while a longer one runs. When does it join, and why is that soon enough?
9. What should the clock do when the pool is empty?

## Traps

- **Running in release order.** Ask: "Does the task that has waited longest go first, or the shortest?" Let them run `queue-order-trap`.
- **Ignoring release times.** Ask: "Can the short task start before it is released?" Let them run `short-late-trap`.
- **Losing the tie-break.** Ask: "Two waiting tasks are equally short. Which goes first, and what in your code decides it?" Let them run `tie-index-trap`.
- **Missing a task released at that very moment.** Ask: "One task ends at 3 and another is released at 3. Is it waiting?" Let them run `release-at-finish`.
- **A clock that overflows.** In C++ or Java, ask: "How late can the clock get, and does that fit in 32 bits?"

## Prerequisites

- Sorting items by a key.
- A min-heap: adding an item, and removing the smallest.
- Comparing pairs by their first value, then their second.
