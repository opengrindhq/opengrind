## Pattern

Look at a number as the primes that multiply to it. Take one prime out by repeated division, or test divisibility against a number made of that prime alone.

## Key insight

A power of three is made of threes and nothing else. Dividing by three takes one out, so a power ends at 1 and any other positive number gets stuck. And the largest power that fits in 32 bits is nineteen threes, so its only positive divisors are powers of three.

## Questions that lead there

1. Show `question`. What are the first few powers of three? Does 1 belong with them?
2. 54 is a multiple of three. What is in it that 81 doesn't have?
3. What does dividing by three do to the numbers that make up `n`? Show `all-threes`, then step through it.
4. When should the dividing stop, and what should be left?
5. What will be left of 54? Show `stuck-on-two`, then step through it.
6. What would the loop do with zero?
7. Now without a loop. How many threes can you multiply before you pass 32 bits? Show `nineteen-threes`, only the long row.
8. Does 81 divide that number? Does 54? Show the rest of the picture, one row at a time.
9. Which positive numbers divide it, then? What must you check before taking the remainder?

## Traps

- **Accepting any multiple of three.** Ask whether six is a power of three. Let them run `divisible-trap`.
- **Forgetting one.** Ask what three to the power zero is. Let them run `one-trap`.
- **Zero in the loop.** Ask what zero divided by three is, and whether that is still a multiple of three. Let them run `zero`.
- **A negative number in the remainder version.** Ask whether -3 divides the constant evenly. Let them run `example-3`.
- **Trusting a logarithm.** Ask whether the computer's logarithm of 243 is exactly 5. Let them run `two-forty-three`.

## Prerequisites

- Division and remainders.
- Powers of an integer, and that any number above 1 is a product of primes.
