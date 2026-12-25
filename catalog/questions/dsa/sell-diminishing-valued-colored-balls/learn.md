## Pattern

Take the largest items from several piles whose items shrink as they are taken. One line decides which items those are, and binary search on the answer finds it.

## Key insight

The sales are the highest prices of all the balls together. So one line decides them: everything above it is sold, and the orders left over sell at it. Raising the line only loses balls, so one count settles a whole side.

## Questions that lead there

1. Show `question`. A colour has 4 balls. What does each of them sell for?
2. Which ball would you sell first, and what does that colour offer next?
3. Why does taking the highest price now never hurt a later sale? Show `one-by-one`, then step through it.
4. How many steps is that when the customer orders a billion balls?
5. Look at the last step. Which prices are gone, and which one is only partly gone?
6. So what single number would tell you nearly every sale?
7. Draw a line at some price and raise it. What happens to the number of balls above it? Show `one-line`, one stage at a time.
8. You count one line, and it has too many balls above it. Which lines are settled? What if the count fits?
9. What are the lowest and the highest line worth trying? Show `halve-lines`, then step through it.
10. How could you count the balls above a line without visiting every colour? Show `count-above`, then step through it.
11. You have the line. How do you add up 4, 5 and 6 without a loop? What is still missing? Show `add-up`, then step through it.
12. Why are there always enough balls priced at the line for the orders left over?

## Traps

- **Forgetting the orders left over.** Ask: "How many balls have you sold so far, and how many were ordered?" Let them run `trap-leftover`.
- **Emptying the biggest colour first.** Ask what the smaller colour offers after one sale. Let them run `trap-biggest-pile`.
- **Starting the sum at the line.** The prices sold start one above it. Ask for the lowest price a colour of 6 sells above a line at 3. Let them run `example-1`.

## Prerequisites

- Binary search for the first value that passes a check.
- Adding up a run of numbers: first plus last, times how many, halved.
- A max-heap, for the slow version.
