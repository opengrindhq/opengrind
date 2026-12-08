## Pattern

A yes or no question about one number, answered with a formula instead of generating the sequence.

## Key insight

Fibonacci numbers have a checkable shape: n is one exactly when 5 times n squared plus or minus 4 is a perfect square. Once you know that, one square check answers the question and no loop is needed.

## Questions that lead there

1. Write the first ten Fibonacci numbers. How far would a loop have to run to reach 10000?
2. Is there one expression in n that is a perfect square for every Fibonacci number?
3. Try it on 8 and on 10. What two values does the expression give each time?
4. Does a formula that works for one sign also work for the other?

## Traps

- **Calling every square Fibonacci.** Ask what 4 would be in the sequence. Let them run `four`.
- **Checking only one of the two values.** Ask what happens when the other sign is the one that is square. Let them run `five`.
- **Forgetting zero.** Ask where the sequence starts. Let them run `zero`.

## Prerequisites

- Integer arithmetic and perfect squares.
- Generating a sequence with two running values.
