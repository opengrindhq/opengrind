## Pattern

Dynamic programming over the rank of the last number, with prefix sums to add up each row once.

## Key insight

The next letter only compares with the last number, so its rank among the numbers placed is all we need. Arrangements that share that rank share one count.

## Questions that lead there

1. Show `question`. Which numbers does each letter compare?
2. If you place the real numbers from left to right, what must you remember?
3. Suppose we keep only the order so far, and a new number takes a rank. What must the other numbers do? Show `make-room`, then step through it.
4. Do the earlier letters still hold after the others move up? Why?
5. After a D, can the new number take the last number's own rank?
6. How many full arrangements grow this way? Show `every-order`, then step through it.
7. Two arrangements end in a number of the same rank. Can one grow in a way the other can't?
8. So what is enough to count? Show `by-rank`, and ask for each box which ranks above it count.
9. Two boxes next to each other add up almost the same numbers. How could one pass give every sum? Show `running-totals`, then step through it.
10. Why do we add up the whole last row at the end?

## Traps

- **Counting by the number itself.** Nothing then stops a number from being used twice. Ask them to write out every list they count for DI. Let them run `fall-then-rise`.
- **Leaving out the equal rank after a D.** Ask: "What happens to the last number when the new one takes its rank?" Let them run `two-d`.
- **Returning the count without the modulo.** Let them run `big-count-trap`.
- **A negative remainder.** In C++, Java and JavaScript, the whole less a running total can go below zero after the modulo. Ask which of the two can be larger. Let them run `zigzag-200`.

## Prerequisites

- Filling a grid of counts one row at a time.
- Running totals of a list.
- Working modulo a number.
