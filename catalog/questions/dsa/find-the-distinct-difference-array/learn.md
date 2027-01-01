## Pattern

Two running counts, one built from each end, then one subtraction at every index.

## Key insight

A set can follow a part that only gains numbers. The left part gains one at each index. The right part loses one, so its counts are worked out first, by a walk from the end where it only gains numbers too.

## Questions that lead there

1. Show `question`. How many distinct values are in each part? Which value is counted in both?
2. What is the right part at the last index, and what is its count?
3. How would you fill the whole answer with no cleverness at all? Show `recount`, then step through it.
4. Between one index and the next, how many numbers change sides?
5. What can happen to the left count when a number joins it?
6. When a number leaves the right part, can a set tell you whether the count drops?
7. In which direction could you walk so that the right part only gains numbers? Show `tails`, then step through it.
8. When does the count in `tails` go up, and when does it stay the same?
9. The number at index i is in the left part. So which box of `suffix` holds the right count?
10. How much work is left at each index? Show `subtract`, then step through it.

## Traps

- **Working out the right count from the total.** A value in both parts counts once in each. Let them run `shared-values-trap`.
- **Reading the right count from index i instead of i + 1.** The number at i is already in the left part. Let them run `single-element`.
- **Counting numbers instead of distinct values.** Let them run `two-equal`.
- **Dropping a value from the right part when its first copy leaves.** Another copy may still be there. Let them run `example-3`.

## Prerequisites

- Counting distinct values with a set.
- Working out a result for every index in one pass, and reading it in a later pass.
