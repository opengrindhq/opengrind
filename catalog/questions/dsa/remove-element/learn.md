## Pattern

Filtering: one pass over a list that copies the items that pass a test into a new list. The list being read never changes.

## Key insight

Taking a number out moves every number after it. Copying the numbers that stay moves nothing, so one look at each number is enough and none can be skipped.

## Questions that lead there

1. Show `question`. What should come back for this list? How many 3s have to go?
2. How would you do it with no cleverness at all? Show `removals`, then step through it.
3. When one number is taken out, what happens to the numbers after it?
4. Look at the rows of the grid. How many places does each removal touch? What if all 100 numbers are copies?
5. Could you take the copies out during a single walk? Show `skipped`, then step through it, and stop when the red box appears.
6. Which number slid into that place, and why did nobody look at it?
7. What would have to be true for every number to still be in its place when you reach it?
8. If you may not change the list you are reading, where can the numbers that stay go? Show `copy`, then step through it.
9. What comes back when every number equals the value, or when the list is empty?

## Traps

- **Removing only the first copy.** Ask: "How many copies must the answer leave out?" Let them run `repeated-value-trap`.
- **Skipping after a removal.** Ask: "Which number is in the place you just cleared?" Let them run `adjacent-matches`.
- **Comparing the place with the value.** Ask: "Are you testing where the number is, or what it is?" Let them run `mixed-typical`.

## Prerequisites

- Lists, and one walk over them from front to back.
- Adding an item to the end of a list.
