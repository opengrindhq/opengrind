## Pattern

A stream of pushes and pops where each pop needs the current largest value.

## Key insight

A pop only needs the largest waiting value, not the whole order. A structure that keeps the largest value at a known spot, and repairs only one path after each change, makes both push and pop cost O(log n).

## Questions that lead there

1. If you scanned the whole pool on each pop, what would n pops cost?
2. Which value must a pop return, no matter when it was pushed?
3. After a push, which values could be out of place?
4. After a pop, where does the value that was last in the pool go, and why?
5. Can you fix the order by moving one value at a time along a single path?

## Traps

- **Reporting the last value pushed.** Ask whether the newest value is always the largest. Let them run `lifo-trap`.
- **Looking at only one child.** When a value moves down, ask which children it must compare with. Let them run `right-child-trap`.
- **Empty queue.** Ask what a pop should return when nothing is waiting. Let them run `drain-to-empty`.
- **Zero taken for empty.** Ask whether a reported 0 can be a real value. Let them run `zeros-and-empty-pops`.

## Prerequisites

- Arrays and index arithmetic for a tree stored in a list.
- The difference between a stack, a queue and a priority queue.
