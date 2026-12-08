## Pattern

Splitting a number into its digits, then combining them with a rule that depends on how many there are.

## Key insight

The exponent depends on the number itself: it's the count of its digits. Find that count first, and the rest is one pass over the digits.

## Questions that lead there

1. How many digits does 370 have, and how did you know?
2. Does the exponent change from one number to another? What decides it?
3. What is a one-digit number's sum, and does it match the number?
4. What happens to the total when a number has nine digits?

## Traps

- **Using the cube every time.** Ask: "What exponent does a one-digit number use?" Let them run `nine`.
- **Losing a digit while splitting.** Ask whether the loop still has a digit left when it stops. Let them run `one-six-three-four`.
- **Repeated digits.** Ask whether each digit counts once or once per place. Let them run `ninety-nine`.
- **A total too big for 32 bits.** Ask how large the total can get for a 9-digit number. Let them run `max-value`.

## Prerequisites

- Integer division and remainder by 10.
- Powers of whole numbers.
- Converting a number to a string, or peeling digits off with arithmetic.
