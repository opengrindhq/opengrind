## Pattern

One pass over the digits, where the sign of each term is the only state that changes.

## Key insight

A digit's sign depends only on how many digits come before it. Flip one sign per digit and the whole pattern falls out of a single loop.

## Questions that lead there

1. Write out the signs for a five-digit number. Which digit is the odd one out?
2. Does the sign of a digit depend on its value, or on its place in the number?
3. What changes from one digit to the next? Can you record that change in one variable?
4. If you keep a running total, what else do you need to know when you reach the next digit?

## Traps

- **Counting from the last digit.** Ask: "Which digit is positive in a four-digit number?" Let them run `even-length-trap`.
- **Subtracting everything after the first digit.** Ask: "What sign does the last digit get in a three-digit number?" Let them run `subtract-rest-trap`.
- **Zero digits.** A zero still takes a sign and still moves the pattern along. Let them run `zero-digits`.

## Prerequisites

- Reading the digits of a number in order.
- Keeping a running total and a sign across a loop.
