## Pattern

One pass over the tasks, with a hash map from each type to the last day it ran.

## Key insight

A task can run on the later of two days: the next free day, and the day its type has finished resting. Both are known at once, so a wait is one jump, however long it is.

## Questions that lead there

1. Show `question`. The order is fixed, so what is left to decide each day?
2. The first 30 runs on day 2. With a space of 3, on which day can the next 30 run?
3. How would you find the answer by going through the calendar? Show `day-by-day`, then step through it.
4. How many days would that visit for 100,000 tasks of one type and a space of 100,000?
5. When a wait starts, do you already know the day it ends?
6. What are the two things that can hold a task back? If they give two different days, which one wins?
7. What do you need to remember about each type to work that out?
8. Show `jump`, then step through it. What lies to the left of each green cell, and what does that prove?
9. The second 20 needs no break of its own. Where did its rest go?
10. Could holding a task back for a day ever help a later one?

## Traps

- **Counting the gap in tasks, not days.** Ask: "Does a break taken for one type also count as rest for another?" Let them run `trap-two-pairs`.
- **Waiting one day too few.** Ask: "If a type runs on day 1 and one full day must pass, which day is next?" Let them run `pair-same`.
- **Always moving to the day the type is ready.** Ask: "What if that day has already gone by?" Let them run `blocks-then-back`.
- **Adding a full wait at every repeat.** Ask: "Have some of those days passed already?" Let them run `cycle-three`.
- **A day count that overflows.** In C++ or Java, ask how large the answer can get. Let them run `all-same-large`.

## Prerequisites

- Lists and a single pass over them.
- Reading and writing a map by key, and what a lookup costs.
