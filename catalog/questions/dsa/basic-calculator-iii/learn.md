## Pattern

An expression with brackets, read in one pass, where the order of operations decides the answer.

## Key insight

Keep the numbers you are still waiting on in one pile and the pending operators in another. An operator can only be applied once nothing more tightly binding is waiting in front of it. A closing bracket is a point where everything inside it must be finished.

## Questions that lead there

1. If you read `2+3*4` from left to right, when could you safely add the two and the three?
2. What should happen to a plus that sits in front of a times?
3. How do you know when a bracket's contents are finished?
4. Division of a negative number: what does the statement say it rounds to?
5. Why does the answer not depend on how far apart the operands are in the string?

## Traps

- **Rounding division down.** Ask: "What does `(1-4)/2` come to, rounding toward zero?" Let them run `negative-division-trap`.
- **Ignoring rank.** Ask whether every operator should wait for the one before it. Let them run `mixed-precedence`.

## Prerequisites

- Reading a string one character at a time.
- Using a pile that you push onto and pop from.
