## Pattern

Splitting a number into its digits, then combining them with a rule that depends on how many there are.

## Key insight

The exponent comes from the number itself: it is the count of its digits. Find that count first. The rest is one pass over the digits and one comparison at the end.

## Questions that lead there

1. Show `question`. How many digits does this number have, and what does that tell you to do with each one?
2. Would a number with four digits use the same exponent? What decides it?
3. Can you work out the first digit's power before you know how many digits there are?
4. How would you get the count and the digits in code?
5. Raising a digit to the power `k` means multiplying how many copies of it? Show `four-digits`, then step through it.
6. The total and the number are compared once. Why only after the last digit?
7. What changes for a number with two digits? Show `two-digits`, then step through it.
8. What does a one-digit number give, and does it match?
9. What happens if the code always cubes? Show `always-three`, then step through it.
10. For `d` digits, how many multiplications is that at most?

## Traps

- **Using the cube every time.** Ask: "What exponent does a one-digit number use?" Let them run `nine`.
- **Losing a digit while splitting.** Ask whether a digit is left when the loop stops. Let them run `one-six-three-four`.
- **Comparing with a number the loop has used up.** After dividing by 10 until nothing is left, the number is 0. Ask what the total is being compared with. Let them run `nine`.
- **Adding a repeated digit once.** Ask whether each digit counts once, or once for each place. Let them run `five-digit-armstrong`.
- **A total too big for 32 bits.** Ask how large the total can get with nine digits of 9, as in `max-value`. That test can pass even with a 32-bit total, because an overflowed total doesn't match either. So have them work out the size.

## Prerequisites

- Integer division and remainder by 10.
- Powers of whole numbers.
- Turning a number into text and back, or taking digits off with arithmetic.
