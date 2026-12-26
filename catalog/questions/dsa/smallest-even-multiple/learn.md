## Pattern

List the multiples of one number in order, and take the first that is a multiple of the other number too.

## Key insight

The multiples of n start with n, then 2n. An even n is a multiple of 2 already, so it is the answer. An odd n is not, but 2n always is, and no multiple of n lies between them.

## Questions that lead there

1. Show `question`. Which lengths can a row of blue blocks have? And a row of orange ones?
2. You could test 1, 2, 3 and so on. How many numbers might that take before you reach the answer?
3. Show `odd`, then take the first step. Why can the answer never be smaller than n?
4. Is 3 a multiple of 2? How can code tell? Take the next step.
5. What is the next multiple of 3? Do we have to test 4 and 5? Take the next step.
6. Why is 2n even for every odd n? Take the last step, and count the blue blocks.
7. Show `even`. Where does the orange row end when n is 8? Take the next step.
8. What would doubling 8 give? Is it a multiple of both? Then why is it wrong? Take the last step.
9. What is the answer for n = 1?
10. How much work does the code do when n is 150? And when n is 1?

## Traps

- **Always doubling.** Ask: "Is 4 already a multiple of 2?" Let them run `four`.
- **Always returning n.** Ask: "Is 7 a multiple of 2?" Let them run `seven`.

## Prerequisites

- What a multiple of a number is.
- The remainder operator, and what a remainder of 0 means.
