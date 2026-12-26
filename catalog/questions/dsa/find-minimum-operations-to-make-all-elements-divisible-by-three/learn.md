## Pattern

Work out the moves for each number alone, and add them up in one pass.

## Key insight

The multiples of 3 are three apart, so every other number sits right beside one. A number needs no move if its remainder is 0, and one move if it isn't. So the answer is how many numbers have a remainder other than 0.

## Questions that lead there

1. Show `question`. If you move the 5, does anything change for the 8?
2. So what can you work out for each number alone, and what do you do with the results?
3. Take the 5. How many moves is it to a multiple of 3 going down? Going up?
4. Now take 7. Which direction is shorter this time?
5. How many numbers sit between one multiple of 3 and the next?
6. Show `one-move-away`. Can you find a number that needs two moves?
7. Look at the remainders in that picture. Which one means no move, which means down, and which means up?
8. Show `count-needed`, then step through it. Before each step, ask: will the count go up?
9. Why can't any plan use fewer moves than this count?
10. Show `only-down`, then step through it. It adds the remainder. Where does it go wrong, and why is it still right for 9 and 6?

## Traps

- **Adding the remainder.** Ask: "Can a move go up as well as down?" Let them run `remainder-two`, then step through the picture of the wrong version.
- **Counting every number.** Ask whether a number that is already a multiple of 3 needs a move. Let them run `all-multiples`.
- **Trusting a list with no remainder of 2.** Adding the remainder gives the right answer on `all-equal`, where every number is 7. Ask what a 7 and an 8 each need.

## Prerequisites

- The remainder when one number is divided by another.
- Going through a list once while keeping a count.
