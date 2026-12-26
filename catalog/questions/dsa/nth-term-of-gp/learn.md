## Pattern

Fast exponentiation, also called repeated squaring: many equal copies multiplied together, where one product stands for every pair. A remainder is taken after each multiplication.

## Key insight

Term `n` is `a` times `n - 1` copies of `r`. All the copies are equal, so one multiplication, `r × r`, gives the product of every pair. Each round leaves about half as many copies, and a copy with no partner goes into the result.

## Questions that lead there

1. Show `question`. How do you get from one term to the next?
2. Fill in the empty boxes by hand. How many multiplications did it take to reach term 4? Show `one-copy-at-a-time`, then step through it.
3. So how many copies of `r` are in term `n`? Show `one-copy-too-many`, one part at a time.
4. The values grow quickly. Why is it safe to take the remainder after every multiplication?
5. How many multiplications is that when `n` is 100 million?
6. The copies are all the same. If you work out `r × r` once, which other pairs do you now know?
7. Nine copies can't all pair up. What do you do with the one that has no partner? Show `pair-off` and take the first step.
8. Multiply `a`, the result and all the copies left, at any step. What do you always get? Step to the end.
9. About how many rounds do 100 million copies need?
10. What should the code return when `n` is 1? And if `r` is 0 as well? Show `zero-ratio`.

## Traps

- **One copy too many.** Term 1 holds no copy of the ratio, so term 10 holds 9. Let them run `ten-steps-doubling`.
- **Returning 0 whenever the ratio is 0.** Term 1 is still the first number given. Let them run `single-term-zero-ratio`.
- **Multiplying one copy at a time.** The answer is right, but in Python it takes too long when n is near 100 million. Let them run `big-max-gp`.
- **Products that don't fit.** In C++ or Java, a product of two remainders needs 64 bits. Let them run `fifth-term-max` with 32-bit integers.
- **Ordinary numbers in JavaScript.** Large products lose their last digits without BigInt. Let them run `big-max-gp`.

## Prerequisites

- A loop that updates more than one variable.
- Odd and even numbers, and halving that rounds down.
- Remainders.
