## Pattern

A design problem where each call must be fast. Keep the counts up to date, and store the values so that the next answer is always at one end.

## Key insight

Give every copy a level: a value's first copy goes on level 1, its second on level 2. Each level is a stack. The highest level in use holds exactly the values with the most copies, and the newest of them is on top. So a pop looks at one place.

## Questions that lead there

1. Show `question`. After the three pushes, which value comes out first, and why? Which comes out next?
2. How would you answer a pop with no cleverness at all? Show `scan`, then step through it.
3. On the first pop, 8 is on top. Why does 3 come out?
4. What does that cost when 10,000 values are pushed and then popped?
5. Which part of that work could you keep between calls? What would a push and a pop each do to it?
6. The counts tell you which values tie. What do they not tell you?
7. Suppose a value's first copy went in one place, its second in another, its third in another. Where would you look on a pop? Show `levels`, then step through it.
8. After a pop, why does no other value have to move?
9. When the highest level runs empty, which level is the highest now? Why can't it be further down?
10. What goes wrong if a pop forgets to lower the count? Show `stale`, then step through it.

## Traps

- **Never lowering the count.** Ask: "After you pop a value, how many copies are still in the stack?" Let them run `stale-counts`, then step through question 10's picture.
- **Taking the oldest tied value.** Ask: "Of 1 and 2, pushed in that order, which is nearer the top?" Let them run `ties-recent`.
- **Leaving the highest level alone when it runs empty.** Ask what the second pop reads. Let them run `example-1`.

## Prerequisites

- Hash maps for counting, and stacks for last-in, first-out order.
- Designing a class whose methods keep several fields in step.
