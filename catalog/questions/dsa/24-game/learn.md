## Pattern

A search that shrinks a list: pick two items, combine them into one, and repeat on the shorter list.

## Key insight

An expression over four numbers is a sequence of combining two numbers into one. So there is no need to think about brackets. Combine any two numbers, then solve the smaller problem on what is left.

## Questions that lead there

1. How many ways are there to combine two of four cards with one operation?
2. After you combine two cards, what is left, and how many numbers is that?
3. Does the order of the two numbers matter for subtraction and for division?
4. Why should a division by zero be skipped rather than counted?
5. Where do the brackets come from once you combine in a particular order?
6. When do you stop, and what do you compare with 24?

## Traps

- **Left to right only.** Ask whether `6 ÷ (1 − 3 ÷ 4)` can be written without grouping the 3 and the 4 first. Let them run `trap-left-to-right`.
- **Whole-number division.** Ask what `1 ÷ 5` gives if only the whole part is kept. Let them run `trap-integer-division`.

## Prerequisites

- Recursion, and returning from a choice to try the next one.
- Exact fractions, or a tolerance when floating point is used.
- Counting the orders and choices for a small, fixed input.
