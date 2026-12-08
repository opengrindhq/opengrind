## Pattern

Compute a power with a huge exponent by reading the exponent in pieces and keeping every intermediate result small.

## Key insight

Read the exponent from left to right. Moving from the exponent so far to ten times it plus the next digit only needs the tenth power of the running result and one extra power of the base. Taking the remainder at every step keeps all the numbers small.

## Questions that lead there

1. How many digits would a to the power b have if you wrote it out? Could you ever store it?
2. Which parts of the calculation can you reduce without changing the final remainder?
3. If you know a to the power e, how do you get a to the power 10e? And then a to the power 10e plus d?
4. What happens to the exponent when you shrink it modulo a number, and when does that stay safe?
5. Does the base share a factor with 1337? Does that change which shortcuts are safe?
6. If the loop handles one digit per step, how many steps does a 2,000 digit exponent need?

## Traps

- **Shrinking the exponent by a fixed number.** Ask what happens when the base shares a factor with 1337 and the shrunk exponent becomes 0. Let them run `trap-totient-seven`, and then `trap-totient-191`.

## Prerequisites

- Remainders and modular arithmetic, including why reducing after each product is safe.
- Fast exponentiation by repeated squaring.
