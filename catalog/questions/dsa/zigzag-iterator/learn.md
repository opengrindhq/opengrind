## Pattern

Hand out values from several sources in turn, when each source can run out at a different time.

## Key insight

A source that has run out should leave the line, and one that still has values should go to the back. The iterator only ever looks at whoever is first in line.

## Questions that lead there

1. If you alternate by position, what should happen when one list is shorter than the other?
2. On a given turn, what if that list is already empty?
3. How could you keep track of which lists still have values without checking both every time?
4. After a value comes from a list, where should that list go next, and when should it leave?
5. What does has_next need to look at, and does that depend on whose turn it is?

## Traps

- **Stopping at the shorter list.** The tail of the longer list gets dropped. Let them run `edge-first-longer`.
- **Checking only the list whose turn it is.** An empty first list hides the second one. Let them run `edge-empty-first-short`.
- **Checking has_next by consuming.** Asking whether a value exists must not take one away. Let them run `edge-has-next-twice`.

## Prerequisites

- How a queue works: add at the back, take from the front.
- Keeping a position in each list.
- Designing a class with a constructor and two methods.
