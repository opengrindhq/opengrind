## Pattern

Choosing without a condition: make a number that is either 0 or the whole correction, then always apply it.

## Key insight

Guess that b is the minimum and a the maximum. The difference a − b is negative exactly when the guess is wrong, and it is also exactly the amount that repairs it. Its leftmost bit, copied into every place, keeps the difference or wipes it out.

## Questions that lead there

1. Show `question`. How would you solve this if an `if` were allowed?
2. The code must do the same work for every pair. What could you guess about a and b without looking at them?
3. Show `guess-then-fix` up to the guess. For which pairs is the guess right?
4. Work out a − b for both pairs. What does it tell you about the guess? Show the differences.
5. In the bottom pair, what must you add to low, and what must you do to high? Step on to the wrong guess fixed.
6. What should the fix be when the guess was right? Show the last step.
7. Say the rule for the fix in one sentence. Which part of it still sounds like an `if`?
8. How does a computer store whether a number is negative? Show `mask-bits` at its first step.
9. What is left if you shift right by 31 places and fill with copies of the left bit? Show the masks.
10. What does & with all ones do to a number? And with all zeros? Show the fixes.
11. What will happen when the two numbers are equal? Show `same-steps`, then step through it.
12. Why is the fix added to one number and taken from the other? Show `fix-added-twice`, then step through it.

## Traps

- **Adding the fix to both numbers.** Ask: "Low came down by this much. Which way must high go?" Let them run `small-trap`.
- **Filling the shift with zeros.** In Java and JavaScript that is the three-arrow shift. Ask: "What number is a mask with a single one, and which bits of the difference does it keep?" Let them run `example-4`.
- **Shifting by too few places.** Ask them to try 16 places on a large positive difference: "Is the mask still zero?" Let them run `limit-wide`.
- **Hiding the choice.** A library minimum, or indexing a list with a comparison, may pass every test. Ask: "Where is the decision made now?"

## Prerequisites

- Binary numbers, and what & does to two bits.
- Shifting a number right.
- Subtracting a negative number.
