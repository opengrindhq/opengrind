## Pattern

Work through the tokens in order and keep the values you still need in a last-in, first-out order. An operator always acts on the two most recent values.

## Key insight

Each operator consumes the two values read just before it. Keeping those values in order makes the operator's work a simple pop, compute and push. The one thing to watch is the rounding of division for negative results.

## Questions that lead there

1. When an operator arrives, which value is the left operand and which is the right?
2. Which value was read first, and which value was read most recently?
3. If you keep every value you have read, which ones does the next operator need?
4. How would you hold the values so the needed ones are always at hand?
5. What is left after the last token?
6. For a negative quotient that does not divide evenly, what should the result round to?

## Traps

- **Swapping the operands.** Ask: "Which value should the subtraction take away from?" Let them run `subtraction-order`.
- **Rounding division down.** Ask: "What does your language do with a negative quotient?" Let them run `floor-division`.
- **Confusing -7 with the minus operator.** Ask how they tell the two apart. Let them run `single-negative`.

## Prerequisites

- Lists and simple loops.
- Integer arithmetic, including negative numbers.
- Reading an expression from left to right.
