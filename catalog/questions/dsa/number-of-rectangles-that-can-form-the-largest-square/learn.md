## Pattern

A running maximum that carries a count: one pass, two numbers.

## Key insight

A rectangle's largest square has the shorter side as its side. When a bigger side turns up, no earlier rectangle can count any more, so the count starts again at 1.

## Questions that lead there

1. Show `question`. Take the first rectangle, 8 by 3. What is the largest square you can cut from it?
2. Which of the two sides decided that, and why? Show `cut-squares`, then step through it.
3. Each rectangle is now one number. What is the question asking about that list of numbers?
4. How would you answer it with the list in front of you? Show `count-sides`, then step through it.
5. What does the list cost for a thousand rectangles? Which of its numbers can still matter once a bigger one has turned up?
6. Suppose you may remember only two numbers while you read. Which two?
7. The next side can be bigger, equal or smaller. What happens to your two numbers in each case? Show `one-reading`, then step through it.
8. What goes wrong if a bigger side turns up and the count stays as it was? Show `old-count`, then step through it.

## Traps

- **Not resetting the count.** Ask what happens to the rectangles already counted when a bigger side arrives. Let them run `early-lead-trap`.
- **Taking the longer side.** Ask them to fit a square of side 8 in a rectangle 8 by 3. Let them run `example-1`.
- **Counting the new biggest twice.** With two separate checks, a bigger side sets the count to 1, then equals the new best and adds 1 more. Let them run `lone-rectangle`.
- **Forgetting ties.** An equal side must add 1. Let them run `matched-pair`.
- **Returning the side.** The answer is how many rectangles, not how big the square is. Let them run `example-1`.

## Prerequisites

- Looping over a list of pairs.
- Finding the largest number in a list with one loop.
