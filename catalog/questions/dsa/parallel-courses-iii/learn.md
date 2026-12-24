## Pattern

Topological sort that carries a value: handle each course after its prerequisites, and pass its finish month on to the courses that wait for it.

## Key insight

A course starts when the last of its prerequisites ends, so its finish is that month plus its own time. If every course is handled after all its prerequisites, each finish is final the first time it is worked out.

## Questions that lead there

1. Show `question`. Which courses can start at month 0?
2. When can course 3 start, and which of the two courses before it decides that?
3. So what is the finish month of any course, if you know the finish of each prerequisite?
4. Guess that each course finishes after its own time, then read the pairs to correct it. Show `passes`, then step through it. Why was the first new number for course 5 too low?
5. How many passes could a long chain need, if its pairs are listed backwards?
6. When is a course's finish month sure to be final?
7. Which courses are sure from the start, and how can we notice when another one becomes sure?
8. Show `take`, then step through it. What does a course tell the ones that wait for it?
9. Course 4 ends before course 3 but is taken after it. Why does course 5 still get the right start?

## Traps

- **Looking only one step back.** A course waits for its prerequisites' own waits too. Let them run `two-hop`.
- **One pass over the pairs in the order given.** A pair can be read before its prerequisite's finish is final. Let them run `chain-listed-backwards`.
- **Keeping the last finish passed on, or the earliest, and not the latest.** The course taken last may not be the one that ends last. Let them run `diamond`.
- **Adding up all the times.** Courses that run side by side overlap. Let them run `no-prerequisites`.

## Prerequisites

- Graphs as lists of links, and counting the links into a node.
- A queue: first in, first out.
- Keeping the largest value seen so far.
