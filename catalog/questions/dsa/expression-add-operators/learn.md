## Pattern

Build every candidate one piece at a time, and prune as you go, using a little bookkeeping so you never re-evaluate a finished prefix.

## Key insight

Each place between two digits has four choices. Only multiplication needs care, because it binds before the others. If you keep the total so far and the last term separately, a multiplication only changes the last term, and you can keep building without evaluating from scratch.

## Questions that lead there

1. How many expressions can one string of ten digits make?
2. If you have built part of an expression, what does the rest depend on?
3. Suppose the next operator is a multiplication. Which part of the total changes?
4. How can you undo that part and add back the new product, without rebuilding the expression?
5. When can you stop building a branch, and what must be true of the number you start with?

## Traps

- **Evaluating left to right.** Ask what 1+2*3 gives, and which step your method does first. Let them run `precedence-trap`.
- **Allowing numbers with a leading zero.** Ask whether 05 is a number you can write in an expression. Let them run `leading-zero-trap`.
- **Forgetting the whole number as an expression.** Ask what a one-digit string should return. Let them run `single-digit-match`.
- **Only checking positive targets.** Ask what a negative total can come from. Let them run `negative-target`.

## Prerequisites

- Recursion, and how to undo a choice when a branch is finished.
- Operator precedence: multiplication before addition and subtraction.
- Writing a short string from parts in a loop.
