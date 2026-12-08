## Pattern

Divide the problem in half, then combine the two halves: square a result instead of multiplying again and again.

## Key insight

For an even exponent, `x` to the power `n` is the square of `x` to the power `n / 2`. For an odd one, it is `x` times the power of `n - 1`. Each square halves the remaining work, so at most 32 rounds cover any 32-bit exponent.

## Questions that lead there

1. How many multiplications does the one-at-a-time loop need when `n` is two billion?
2. If you already know `x` to the power `n / 2`, how do you get the full power?
3. What is different when `n` is odd?
4. What does a negative exponent mean, and what is the easiest way to handle it?
5. Which number can you not negate if it is stored in 32 bits?
6. Can the answer, or an intermediate square, be bigger than the limits? Which of them matter?

## Traps

- **Ignoring the sign of the exponent.** A negative exponent needs the reciprocal. Let them run `negative-both`.
- **Negating the smallest exponent in 32 bits.** The positive partner does not fit. Let them run `min-exponent-tiny`.
- **Multiplying one at a time.** The answer is right, but a huge exponent takes too long. Let them run `max-positive-exponent`.

## Prerequisites

- Binary digits, and testing a bit with odd and even.
- Recursion or a loop that combines halves of a problem.
