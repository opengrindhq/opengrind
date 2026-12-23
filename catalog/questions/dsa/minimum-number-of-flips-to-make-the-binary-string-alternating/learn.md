## Pattern

A sliding window of fixed size over the string written twice. Each window is one rotation.

## Key insight

The two alternating strings are opposite in every place. So a rotation that differs from one in `c` places differs from the other in `n - c`. Lay one fixed pattern under the doubled string, and moving the window changes the count only at the character that enters and the one that leaves.

## Questions that lead there

1. Show `question`. Without rotating, how many different strings could the result be?
2. How many flips does it take to reach one of them?
3. Rotating is free. How would you find the best start with no cleverness at all? Show `every-rotation`, then step through it.
4. Look at the two rows of targets. How many red cells are in each column, and why?
5. So if you know one count, what is the other?
6. How many comparisons is this for 100,000 characters?
7. Look at the grid. What changes from one rotation to the next?
8. If you write the string twice, where does each rotation sit in it?
9. The pattern stays still and the window moves. Which characters can change the count? Show `slide`, then step through it.
10. Which window gives the answer, and from which of the two counts?

## Traps

- **Checking one target only.** Ask what a high count says about the opposite pattern. Let them run `ten-trap`.
- **Skipping the rotation.** Ask which operation is free, and whether they have used it. Let them run `short-zero-run`.
- **Forgetting the character that leaves.** Ask how many characters the count covers after the window has moved. Let them run `ends-touch`.
- **Worrying about windows that start at an odd position.** There the pattern begins with 1. Ask which target each of the two counts is for, and whether both are still checked.

## Prerequisites

- Counting the places where two strings of the same length differ.
- Updating a count when one item enters and one leaves.
- The remainder operator, to read a string as if it were written twice.
