## Pattern

Write the sum with one unknown, then solve for it instead of searching.

## Key insight

The first number is 1 below the middle and the last is 1 above, so the differences cancel. The sum is always three times the middle number.

## Questions that lead there

1. Show `question`. If you knew one of the three numbers, would you know the other two?
2. How would you find them with no cleverness at all? Show `scan`, then step through it.
3. Look at the sums tried. How much does each one grow, and why?
4. About how many tries is that when `num` is near 10^15?
5. Show `level` up to the three numbers. How does the first row compare with the middle one? And the last?
6. Move one block so that all the rows match. What does that say about the sum?
7. So if you know only the sum, which of the three numbers can you find first? Show `divide`, then step through it.
8. What happens when `num` is 10? Show `left-over`, then step through it.
9. Could there ever be two different answers for one `num`?

## Traps

- **Skipping the remainder check.** Ask them to add up the three numbers they return for 4. Let them run `four-trap`.
- **Taking `num / 3` as the first number.** Ask which row of blocks already has the right length. Let them run `six`.
- **Searching only from 0 or 1.** Ask whether the first number can be negative. Let them run `example-1`.

## Prerequisites

- Division with a remainder.
- Writing a simple sum with one unknown, such as `x + (x + 1)`.
