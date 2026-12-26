## Pattern

Test every number in a fixed range, and count the ones that pass both tests.

## Key insight

A factor of a number is never larger than the number itself. So no common factor is above the smaller of `a` and `b`, and testing can end there.

## Questions that lead there

1. Show `question`. What does it mean for a number to be in both rows?
2. You are given one number, say 5. How do you test whether it is a common factor of 8 and 20?
3. With no cleverness at all, which numbers would you test?
4. Could 9 divide 8? Could anything above 8? So where can testing end?
5. Show `check-both` at its start. Why are the numbers from 9 to 20 grey?
6. Step through `check-both`. Before each step, ask which rows will turn blue, and whether the count goes up.
7. Both 5 and 8 are blue in only one row. Why are they not counted?
8. Show `one-number`. Where does it go wrong, and which division would have caught it?
9. Show `stop-short`. Which number is never tested, and why does it matter here?
10. How many divisions does the loop make when both numbers are 1000?

## Traps

- **Testing only one number.** Ask what makes a factor common. Let them run `trap-only-first`: the loop returns 2, and the answer is 1.
- **Ending one number early.** Ask whether the smaller number can divide the larger one. Let them run `trap-smaller-divides`: the loop returns 1, and the answer is 2.
- **Returning the largest common factor, not how many there are.** Ask what the question wants back. Let them run `equal-pair`: the answer is 9, not 36.

## Prerequisites

- Division with a remainder, and the remainder operator.
- Loops over a range of whole numbers.
