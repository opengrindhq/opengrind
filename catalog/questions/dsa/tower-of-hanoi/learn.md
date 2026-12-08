## Pattern

A problem that splits into a smaller copy of itself plus one fixed step, where the rods change roles at each level.

## Key insight

The largest disk moves only once, and only when every other disk sits on the spare rod. Once it has moved, the smaller stack faces the same problem on a smaller scale. So the whole job reduces to two moves of a smaller stack and one move of the largest disk.

## Questions that lead there

1. With one disk, how many moves are needed? With two disks?
2. With two disks, what must happen to the small disk before the large one can move?
3. Where can the small disk go, and what does that do to the target rod?
4. Suppose a smaller stack could be moved anywhere you like. How would you move the largest disk?
5. After the largest disk has moved, what is left to do, and is it the same kind of job?
6. How many moves does that plan use, and how does the count grow with each extra disk?

## Traps

- **Moving the smaller stack straight to the target.** Ask: where must the largest disk land, and what is sitting there? Let them run `two-disks`.
- **Swapping the spare and target rods.** Ask which rod is free at each step. Check the output on `five-disks`.

## Prerequisites

- Writing a function that calls itself on a smaller input.
- Following a stack: the top item is the only one you can take.
