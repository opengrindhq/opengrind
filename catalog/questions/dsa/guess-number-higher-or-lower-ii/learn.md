## Pattern

Interval dynamic programming: try every split of a range, pay for it, and read both sides from shorter ranges already solved.

## Key insight

A first guess costs its own number plus the dearer of its two sides, because the hidden number may be on either. Both sides are shorter ranges, so solve the short ones first.

## Questions that lead there

1. Show `question`. What does a wrong guess cost, and what does it tell you?
2. If every guess cost the same, how would you play? Show `halving`, then step through it. Why are the two halves not equal in price?
3. After a wrong guess, you don't choose the side. How much money must you keep ready?
4. What does a range with one number cost? And an empty side?
5. Which number should go first? Show `every-guess`, then step through it. What are the three prices for the whole range?
6. Which ranges were worked out more than once? What decides the cost of a range?
7. If you write each range's cost down once, which ranges must be ready first?
8. Show `ranges`, then step through it. Where in the table are the two sides of this guess?
9. How many ranges are there, and how many guesses does each one try?

## Traps

- **Guessing the middle.** Ask: "Are the two halves equal in price?" Let them run `midpoint-trap`.
- **Planning for the cheaper side.** Ask: "What if the number is on the other side?" Let them run `cheap-side-trap`.
- **Adding both sides.** The number is on only one of them, so only the dearer one counts. Let them run `six`.
- **Paying for the last number.** When one number is left, the guess is right and free. Let them run `one-number`.
- **Filling the table row by row from the top.** The side above the guess is read before it is filled. Let them run `cheap-side-trap`.
- **Solving the same range again.** Ask how often a short range comes up in the plain recursion. Let them run `forty` with it and watch the time run out.

## Prerequisites

- Recursion on a smaller version of the same question.
- A table that stores the answers to smaller questions, filled in an order where each one is ready before it is read.
