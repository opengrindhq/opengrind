## Pattern

Binary search for an edge, not for a value. In a sorted array, the size of a block is the difference between its two edges.

## Key insight

Count the values below the target, then count the values that are the target or less. The gap between the two counts is the number of copies. In a sorted array each count is also a position, so one halving search finds it.

## Questions that lead there

1. Show `question`. What are we counting?
2. What would you do with no cleverness at all? Show `scan`, then step through it. How many looks is that for a million values?
3. The array is sorted. What does that say about where the copies sit?
4. Say you know how many values are below 8, and how many are 8 or less. What can you work out from those two counts? Show `subtract`, then step through it.
5. If three values are below 8, at which position does the first value that isn't below 8 sit?
6. You look at the middle, and it is too low. What do you know about everything before it?
7. You look at the middle, and it is an 8. Is it the first 8? Which way should the first search go?
8. Show `halve`, then step through it. When do you know a search is over?
9. How can the same function do the second search?
10. What do the two searches give when the target isn't there? Show `missing`, then step through it.

## Traps

- **Stopping at the first match.** Ask: "You found one 3. How do you know there isn't another beside it?" Let them run `many-copies`.
- **Counting to the end of the array.** Ask what comes after the last copy. Let them run `mid-run`.
- **Walking outwards from one copy.** Ask how many steps the walk takes when every value is the target. Let them think about `all-equal-hit` with a million cells.
- **Reading past the end.** Ask where the second search ends when the block runs to the end of the array. Let them run `target-at-end`.

## Prerequisites

- Arrays, positions that start at 0, and what sorted order promises.
- Ordinary binary search: look at the middle and drop a half.
