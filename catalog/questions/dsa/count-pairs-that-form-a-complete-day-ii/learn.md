## Pattern

Count pairs by a key. Count the items seen so far by the one value that matters, and read each new item's partners from those counts.

## Key insight

Only the hours left over after whole days matter. A task that leaves 8 needs one that leaves 16, and one that leaves 0 needs another 0. So one look at the counts of the earlier tasks gives all the pairs a task makes with them.

## Questions that lead there

1. Show `question`. Which two of these tasks add up to a whole number of days?
2. How would you count the pairs with no cleverness at all? Show `every-pair`, then step through it.
3. How many pairs is that for 500,000 tasks?
4. Look at the rows of 16 and 40 in the grid. Why is the column of 8 green in both?
5. So what about a task's length matters, and what doesn't?
6. A task leaves 8 hours over. What must its partner leave?
7. And a task that leaves 0?
8. Going through the tasks in order, what would you want to know about the earlier ones? Show `count-leftovers`, then step through it.
9. At the task of 8 hours, how did one look find two pairs?
10. Why does the task join its own count only after the look?

## Traps

- **Looking for a leftover of 24.** Ask what a task of 24 hours needs from its partner. Let them run `four-equal`.
- **Counting the task before the look.** Ask whether a task of 12 hours would find itself. Let them run `twelve-five-thirtysix`.
- **Only counting sums of exactly 24.** Ask whether 12 and 36 make whole days. Let them run `example-2`.
- **A total that overflows.** Ask how many pairs 500,000 tasks of whole days make, and whether that fits in 32 bits. In C++ or Java, let them run `all-same-large`.

## Prerequisites

- Arrays and a single pass over them.
- Division with a remainder, and what is left over.
