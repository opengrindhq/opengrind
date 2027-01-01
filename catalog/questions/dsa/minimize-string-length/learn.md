## Pattern

Count different values with a set, after showing that a game of deletions always ends the same way.

## Key insight

An operation deletes another copy of the chosen letter, never the chosen one. So every letter can be cut down to one copy, and that copy stays.

## Questions that lead there

1. Show `question`. Choose the last k. Which letter can it delete?
2. Is the k you chose still there afterwards?
3. What happens if you go on like this from left to right? Show `delete-copies`, then step through it.
4. Why can nothing more be deleted from the last string?
5. Now think of one letter with five copies. How many of them can go?
6. Can the last one ever be deleted? What would have to be there to delete it?
7. Would another order of deletions end with a different length?
8. So what do we need to count, and what could hold each letter once? Show `count-letters`, then step through it.
9. How large can the set get?

## Traps

- **Merging only neighbours.** Counting runs of equal letters misses copies that sit apart. Ask how far away the nearest copy may be. Let them run `abab-trap`, where this gives 4.
- **Cancelling in pairs.** Two copies don't remove each other, so an even count doesn't leave none. Ask which of the two is still there. Let them run `abab-trap`, where this gives 0.
- **One deletion per letter.** A letter with four copies can lose three, not one. Let them run `example-2`, where this gives 3.
- **Stepping on after a deletion.** When playing it out, the next letter has just moved into this position. Stepping on skips it. Let them run `example-2`, where this gives 2.

## Prerequisites

- Walking a string one letter at a time.
- A set, and that adding a value it already holds changes nothing.
