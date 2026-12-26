## Pattern

One pass over the list, with an inner loop that writes the digits of each number at the end of one answer.

## Key insight

A number written as text already has its digits side by side, from left to right. Read them in that order and add each one to the end of the answer. Then both orders are right: the numbers, and the digits inside each number.

## Questions that lead there

1. Show `question`. What list should come out of these two numbers?
2. How many digits does each number add to the answer? Can any method write fewer?
3. How do you see the digits of 506 on paper? In what form could the code have them side by side like that?
4. Where in the answer does each new digit go? Show `digit-by-digit`, then step through it.
5. What happens at a 0, and at a number with one digit?
6. Now divide 14 by 10. Which digit is the remainder, and where does it belong? Show `right-to-left`, then step through it.
7. How would you repair that, and why not reverse the whole answer at the end?
8. Is one cut into tens and units enough for every number? Show `two-parts`, then step through it.
9. How many steps does the longest list take?

## Traps

- **Taking the digits from the right end.** Ask: "Which digit of 14 does your code write first?" Let them run `reverse-trap`.
- **Reversing the whole answer at the end.** Ask: "Which number's digits come first now?" Let them run `reverse-trap`.
- **Cutting each number once.** Ask: "Is 10 a digit?" Let them run `three-digit-trap`.
- **Leaving out a 0.** Ask: "How many digits does 506 have?" Let them run `example-1`.
- **Skipping a number seen before.** Ask: "What should `[7, 7, 7, 7]` give?" Let them run `same-values`.

## Prerequisites

- Turning a number into text, and a character back into a digit.
- A loop inside a loop.
- Division with a remainder, for the wrong idea with 14.
