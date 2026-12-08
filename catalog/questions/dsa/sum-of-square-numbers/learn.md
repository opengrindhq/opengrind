## Pattern

Two pointers over the candidate values, one at each end of the range. The total tells you which pointer to move.

## Key insight

Pair the smallest candidate square with the largest one. If the total is too small, the small candidate must move up, because the large one is already as big as this pairing allows. If the total is too large, the large candidate must move down. Each step rules out a candidate for good, so the walk takes about the square root of c steps.

## Questions that lead there

1. What is the simplest check: try each value of a, and see whether c minus a squared is a perfect square?
2. How many values would that check try for c near two billion?
3. Which values of a and b can possibly work? What is the largest b you ever need?
4. If the total of a squared and b squared is too small, which of the two should change, and why?
5. If the total is too large, which should change instead?
6. Why does moving the pointer you chose never skip a valid pair?

## Traps

- **Checking only the zero case.** Ask: "Does c have to be a square itself?" Let them run `sixty-five`.
- **Moving the wrong pointer.** Ask: "If the total is too small, would a larger b help or hurt?" Let them run `five`.
- **Accepting a total that is too large.** Ask: "Does a total that overshoots c prove that c is a sum of two squares?" Let them run `seven`.

- **Stopping before the pointers meet.** Ask: "Can a and b be the same number?" Let them run `two`.

## Prerequisites

- Perfect squares and integer square roots.
- Why a sum of non-negative terms grows when one term grows.
