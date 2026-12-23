## Pattern

Fast exponentiation, also called repeated squaring: halve the problem by reusing one product for every equal pair.

## Key insight

All the copies of `x` are equal, so one multiplication, `x × x`, gives the product of every pair. Each round leaves half as many copies, and a copy with no partner goes into the result. The result times all the copies left never changes.

## Questions that lead there

1. Show `question`. What does `x` to the power `n` mean, in multiplications?
2. How would you compute it with no cleverness at all? Show `one-at-a-time`, then step through it.
3. How many multiplications is that when `n` is two billion?
4. The copies are all the same. If you work out `x × x` once, which other pairs do you now know?
5. Nine copies can't all pair up. What do you do with the one that has no partner? Show `pair-off` and take the first step.
6. How many copies are left after that one square? What happens to them in the next round? Take the next step.
7. Multiply the result by all the copies left, at any step. What do you always get? Step to the end.
8. About how many rounds does an exponent of two billion need?
9. What does a negative exponent mean, and how can the same loop handle it? Show `negative-power`, then step through it.
10. Which 32-bit integer can't have its sign flipped in 32 bits?

## Traps

- **Ignoring the sign of the exponent.** A negative exponent needs `1 / x`. Let them run `negative-both`.
- **Negating the smallest exponent in 32 bits.** Its positive partner doesn't fit. Let them run `min-exponent-tiny`.
- **Multiplying one at a time.** The answer is right, but a huge exponent takes too long. Let them run `max-positive-exponent`.
- **Losing the copy with no partner.** Halving an odd count rounds down. Ask where the extra copy went, then let them run `negative-base-odd`.

## Prerequisites

- A loop that updates more than one variable.
- Odd and even numbers, and halving that rounds down.
- What a negative exponent means.
