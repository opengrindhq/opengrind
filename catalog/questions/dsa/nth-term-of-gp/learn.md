## Pattern

A repeated multiplication that is really a power, with the result reduced modulo a fixed prime.

## Key insight

The Nth term is the first term times the ratio to the power n - 1. A power with a large exponent can be built in about log2(n) squarings, instead of n multiplications.

## Questions that lead there

1. Write the first three terms. What is term 2 in terms of the first term and the ratio?
2. How many times is the ratio multiplied in to reach term n?
3. If n were close to 10^8, how long would multiplying one term at a time take?
4. Can you reach the eighth power of the ratio with three squarings instead of seven multiplications?
5. Which bits of the exponent tell you which squares to keep?

## Traps

- **Multiplying one term at a time.** Ask how many steps that takes when n is near 10^8. Let them run `big-max-gp`.
- **Off-by-one exponent.** Ask how many multiplications happen between term 1 and term n. Let them run `ten-steps-doubling`.
- **Zero ratio shortcut.** Ask what term 1 is when the ratio is zero. Let them run `single-term-zero-ratio`.
- **Overflow past the modulus.** Ask whether 50 times 100 to the fourth power fits in 32 bits, and what size the product of two residues near 10^9 can reach. Let them run `fifth-term-max`.

## Prerequisites

- Integer arithmetic and the modulo operator.
- Writing a whole number in binary.
